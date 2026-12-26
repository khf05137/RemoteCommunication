using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Renci.SshNet;

namespace Common.Net
{
    public sealed class ScpClient : FileTransferClient
    {
        public static async Task<ScpClient> OpenAsync(string host, string user, string password,
            string hostKeySha256, int port = 22, int timeoutMs = 30000,
            CancellationToken token = default)
        {
            ValidateConnection(host, user, password, port, timeoutMs);
            token.ThrowIfCancellationRequested();
            var client = new Renci.SshNet.ScpClient(host, port, user, password, RemotePathTransformation.ShellQuote);
            try
            {
                SshHostKey.Require(client, hostKeySha256);
                client.ConnectionInfo.Timeout = client.OperationTimeout = TimeSpan.FromMilliseconds(timeoutMs);
                await client.ConnectAsync(token).ConfigureAwait(false);
                return new ScpClient(client);
            }
            catch { client.Dispose(); throw; }
        }

        readonly Renci.SshNet.ScpClient client;
        ScpClient(Renci.SshNet.ScpClient client) => this.client = client;

        static string FileName(string path) => path.StartsWith("-", StringComparison.Ordinal) ? "./" + path : path;

        protected override Task SendAsync(Stream source, string path, CancellationToken token)
            => RunAsync(() => client.Upload(source, FileName(path)), token);

        protected override Task ReceiveAsync(string path, Stream destination, CancellationToken token)
            => RunAsync(() => client.Download(FileName(path), destination), token);

        async Task RunAsync(Action operation, CancellationToken token)
        {
            // SSH.NET SCP uses synchronous transfers. Close this connection to cancel.
            try
            {
                using (token.Register(Dispose))
                    await Task.Run(operation, token).ConfigureAwait(false);
            }
            catch
            {
                token.ThrowIfCancellationRequested();
                throw;
            }
            token.ThrowIfCancellationRequested();
        }

        protected override void Close() => client.Dispose();
    }
}
