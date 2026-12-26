using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;

namespace RemoteFileTransfer.Ftp
{
    public sealed class FtpProvider : IFileTransferProvider
    {
        public async Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            var port = s.Port ?? s.FtpPort;
            s.ValidateConnection(password, port);
            var session = new Session(s.Host, port, new NetworkCredential(s.User, password), s.TimeoutMs);
            try
            {
                await session.CheckLoginAsync(token).ConfigureAwait(false);
                return session;
            }
            catch { session.Dispose(); throw; }
        }

        sealed class Session : FileTransferBase
        {
            readonly string root;
            readonly NetworkCredential credentials;
            readonly int timeout;
            readonly CancellationTokenSource lifetime = new CancellationTokenSource();

            internal Session(string host, int port, NetworkCredential credentials, int timeout)
            {
                if (Uri.CheckHostName(host) == UriHostNameType.Unknown)
                    throw new ArgumentException("Expected a host name or IP address.", nameof(host));
                root = new UriBuilder(Uri.UriSchemeFtp, host, port).Uri.AbsoluteUri;
                this.credentials = credentials;
                this.timeout = timeout;
            }

            internal Task CheckLoginAsync(CancellationToken token)
                => RequestAsync(WebRequestMethods.Ftp.PrintWorkingDirectory, "", null, token);

            protected override Task SendAsync(Stream source, string path, CancellationToken token)
                => RequestAsync(WebRequestMethods.Ftp.UploadFile, path, source, token);

            protected override Task ReceiveAsync(string path, Stream destination, CancellationToken token)
                => RequestAsync(WebRequestMethods.Ftp.DownloadFile, path, destination, token);

            async Task RequestAsync(string method, string path, Stream data, CancellationToken token)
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
                request.KeepAlive = false;
                request.Timeout = request.ReadWriteTimeout = timeout;

                using (var limit = CancellationTokenSource.CreateLinkedTokenSource(token, lifetime.Token))
                {
                    limit.CancelAfter(timeout);
                    try
                    {
                        using (limit.Token.Register(request.Abort))
                        {
                            if (method == WebRequestMethods.Ftp.UploadFile)
                            {
                                using (var output = await request.GetRequestStreamAsync().ConfigureAwait(false))
                                    await data.CopyToAsync(output, 81920, limit.Token).ConfigureAwait(false);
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
                        throw;
                    }
                }
            }

            protected override void Close() => lifetime.Cancel();
        }
    }
}
