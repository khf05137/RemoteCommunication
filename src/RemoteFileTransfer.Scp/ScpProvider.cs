using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;
using Renci.SshNet;

namespace RemoteFileTransfer.Scp
{
    public sealed class ScpProvider : IFileTransferProvider
    {
        public async Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            var port = s.Port ?? s.ScpPort;
            s.ValidateConnection(password, port);
            string pin = s.HostKeySha256?.Trim();
            if (string.IsNullOrEmpty(pin)) throw new ArgumentException("HostKeySha256 is required.");
            if (pin.StartsWith("SHA256:", StringComparison.Ordinal)) pin = pin.Substring(7);
            pin = pin.TrimEnd('=');
            var client = new ScpClient(s.Host, port, s.User, password, RemotePathTransformation.ShellQuote);
            try
            {
                client.HostKeyReceived += (sender, e) =>
                    e.CanTrust = string.Equals(e.FingerPrintSHA256, pin, StringComparison.Ordinal);
                client.ConnectionInfo.Timeout = client.OperationTimeout = TimeSpan.FromMilliseconds(s.TimeoutMs);
                await client.ConnectAsync(token).ConfigureAwait(false);
                return new Session(client);
            }
            catch { client.Dispose(); throw; }
        }

        sealed class Session : FileTransferBase
        {
            readonly ScpClient client;
            internal Session(ScpClient client) => this.client = client;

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
}
