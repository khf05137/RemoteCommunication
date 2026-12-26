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
            var session = new Session(s.Host, port, new NetworkCredential(s.User, password), s.TimeoutMs, s.KeepAlive);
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
            readonly bool keepAlive;
            readonly string group = Guid.NewGuid().ToString("N");
            volatile bool idle;
            readonly NetworkCredential credentials;
            readonly int timeout;
            readonly CancellationTokenSource lifetime = new CancellationTokenSource();

            internal Session(string host, int port, NetworkCredential credentials, int timeout, bool keepAlive)
            {
                if (Uri.CheckHostName(host) == UriHostNameType.Unknown)
                    throw new ArgumentException("Expected a host name or IP address.", nameof(host));
                root = new UriBuilder(Uri.UriSchemeFtp, host, port).Uri.AbsoluteUri;
                this.credentials = credentials;
                this.timeout = timeout;
                this.keepAlive = keepAlive;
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
                idle = false;
                using (var limit = CancellationTokenSource.CreateLinkedTokenSource(token, lifetime.Token))
                {
                    limit.CancelAfter(timeout);
                    try
                    {
                        await ExecuteAsync(uri, method, data, keepAlive, timeout, limit.Token).ConfigureAwait(false);
                        idle = keepAlive;
                    }
                    catch (Exception ex)
                    {
                        token.ThrowIfCancellationRequested();
                        if (lifetime.IsCancellationRequested)
                            throw new ObjectDisposedException(nameof(IFileTransfer));
                        if (limit.IsCancellationRequested || (ex as WebException)?.Status == WebExceptionStatus.Timeout)
                            throw new TimeoutException("FTP request timed out.", ex);
                        throw;
                    }
                }
            }

            async Task ExecuteAsync(Uri uri, string method, Stream data, bool reuse, int timeoutMs,
                CancellationToken token)
            {
                for (int attempt = 0; ; attempt++)
                {
                    token.ThrowIfCancellationRequested();
                    var request = (FtpWebRequest)WebRequest.Create(uri);
                    request.Method = method;
                    request.Credentials = credentials;
                    request.Proxy = null;
                    request.UsePassive = true;
                    request.UseBinary = true;
                    request.ConnectionGroupName = group;
                    request.KeepAlive = reuse;
                    request.Timeout = request.ReadWriteTimeout = timeoutMs;

                    using (token.Register(request.Abort))
                    {
                        try
                        {
                            if (method == WebRequestMethods.Ftp.UploadFile)
                            {
                                Stream output;
                                try
                                {
                                    output = await request.GetRequestStreamAsync().ConfigureAwait(false);
                                }
                                catch (NullReferenceException ex) when (attempt == 0 && reuse &&
                                    ex.StackTrace?.Contains("System.Net.FtpWebRequest.EndGetRequestStream(") == true)
                                {
                                    // Observed on .NET Framework after an idle disconnect.
                                    // Never replay a transfer after writing any payload.
                                    request.Abort();
                                    continue;
                                }
                                using (output)
                                    await data.CopyToAsync(output, 81920, token).ConfigureAwait(false);
                            }

                            using (var response = await request.GetResponseAsync().ConfigureAwait(false))
                            {
                                if (method == WebRequestMethods.Ftp.DownloadFile)
                                {
                                    using (var input = response.GetResponseStream())
                                        await input.CopyToAsync(data, 81920, token).ConfigureAwait(false);
                                }
                            }
                            token.ThrowIfCancellationRequested();
                            return;
                        }
                        catch (WebException ex)
                        {
                            ex.Response?.Dispose();
                            throw;
                        }
                    }
                }
            }

            protected override void Close()
            {
                lifetime.Cancel();
                // Only a successful, idle request can leave a reusable control connection.
                // Do not open a new session just to send QUIT after an error.
                if (!idle) return;
                int closeTimeout = Math.Min(timeout, 2000);
                using (var limit = new CancellationTokenSource(closeTimeout))
                {
                    try
                    {
                        ExecuteAsync(new Uri(root), WebRequestMethods.Ftp.PrintWorkingDirectory,
                            null, false, closeTimeout, limit.Token).GetAwaiter().GetResult();
                    }
                    catch (Exception ex) when (ex is WebException || ex is IOException ||
                        ex is OperationCanceledException || ex is ObjectDisposedException)
                    {
                        // Best effort: the server may already have closed the control socket.
                        System.Diagnostics.Trace.TraceWarning("FTP close failed: {0}", ex.GetType().Name);
                    }
                }
            }
        }
    }
}
