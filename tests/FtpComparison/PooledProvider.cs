using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;

namespace Comparison
{
    public sealed class PooledProvider : IFileTransferProvider
    {
        public int Retries;
        public int CloseErrors;
        public async Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            var port = s.Port ?? s.FtpPort;
            s.ValidateConnection(password, port);
            var session = new Session(this, s.Host, port, new NetworkCredential(s.User, password), s.TimeoutMs);
            try
            {
                await session.CheckLoginAsync(token).ConfigureAwait(false);
                return session;
            }
            catch { session.Dispose(); throw; }
        }

        sealed class Session : FileTransferBase
        {
            readonly PooledProvider owner;
            readonly string group = Guid.NewGuid().ToString("N");
            bool connected;
            readonly string root;
            readonly NetworkCredential credentials;
            readonly int timeout;
            readonly CancellationTokenSource lifetime = new CancellationTokenSource();

            internal Session(PooledProvider owner, string host, int port, NetworkCredential credentials, int timeout)
            {
                if (Uri.CheckHostName(host) == UriHostNameType.Unknown)
                    throw new ArgumentException("Expected a host name or IP address.", nameof(host));
                this.owner = owner;
                root = new UriBuilder(Uri.UriSchemeFtp, host, port).Uri.AbsoluteUri;
                this.credentials = credentials;
                this.timeout = timeout;
            }

            internal async Task CheckLoginAsync(CancellationToken token)
            {
                await RequestAsync(WebRequestMethods.Ftp.PrintWorkingDirectory, "", null, token).ConfigureAwait(false);
                connected = true;
            }

            protected override Task SendAsync(Stream source, string path, CancellationToken token)
                => RequestAsync(WebRequestMethods.Ftp.UploadFile, path, source, token, retry: true);

            protected override Task ReceiveAsync(string path, Stream destination, CancellationToken token)
                => RequestAsync(WebRequestMethods.Ftp.DownloadFile, path, destination, token);

            async Task RequestAsync(string method, string path, Stream data, CancellationToken token, bool retry = false, bool final = false)
            {
                token.ThrowIfCancellationRequested();
                // FTP URI /name is login-relative. /%2Fname is absolute on the server.
                var uri = new Uri(root + Uri.EscapeDataString(path));
                var request = (FtpWebRequest)WebRequest.Create(uri);
                request.Method = method;
                request.Credentials = credentials;
                request.Proxy = null;
                request.UsePassive = true;
                request.UseBinary = true;
                request.ConnectionGroupName = group;
                request.KeepAlive = !final;
                request.Timeout = request.ReadWriteTimeout = timeout;

                using (var limit = CancellationTokenSource.CreateLinkedTokenSource(token, lifetime.Token))
                {
                    limit.CancelAfter(final ? Math.Min(timeout, 2000) : timeout);
                    bool acquiring = false;
                    try
                    {
                        using (limit.Token.Register(request.Abort))
                        {
                            if (method == WebRequestMethods.Ftp.UploadFile)
                            {
                                acquiring = true;
                                using (var output = await request.GetRequestStreamAsync().ConfigureAwait(false))
                                {
                                    acquiring = false;
                                    await data.CopyToAsync(output, 81920, limit.Token).ConfigureAwait(false);
                                }
                            }

                            using (var response = await request.GetResponseAsync().ConfigureAwait(false))
                            {
                                if (method == WebRequestMethods.Ftp.DownloadFile)
                                {
                                    using (var input = response.GetResponseStream())
                                        await input.CopyToAsync(data, 81920, limit.Token).ConfigureAwait(false);
                                }
                            }
                            limit.Token.ThrowIfCancellationRequested();
                        }
                    }
                    catch (Exception ex)
                    {
                        (ex as WebException)?.Response?.Dispose();
                        token.ThrowIfCancellationRequested();
                        if (lifetime.IsCancellationRequested)
                            throw new ObjectDisposedException(nameof(IFileTransfer));
                        if (limit.IsCancellationRequested || (ex as WebException)?.Status == WebExceptionStatus.Timeout)
                            throw new TimeoutException("FTP request timed out.", ex);
                        // Only the observed stale-stream failure, before copying any bytes.
                        if (retry && acquiring && ex is NullReferenceException &&
                            ex.StackTrace?.Contains("FtpWebRequest.EndGetRequestStream") == true)
                        {
                            Interlocked.Increment(ref owner.Retries);
                            await RequestAsync(method, path, data, token).ConfigureAwait(false);
                            return;
                        }
                        throw;
                    }
                }
            }

            protected override void Close()
            {
                try
                {
                    if (connected)
                        RequestAsync(WebRequestMethods.Ftp.PrintWorkingDirectory, "", null,
                            CancellationToken.None, final: true).GetAwaiter().GetResult();
                }
                catch (Exception e)
                {
                    Interlocked.Increment(ref owner.CloseErrors);
                    Console.WriteLine("CLOSE " + e.GetType().Name);
                }
                finally { lifetime.Cancel(); }
            }
        }
    }
}
