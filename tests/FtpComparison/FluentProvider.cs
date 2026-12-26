using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentFTP;
using KnowledgeCommunication;

namespace Comparison
{
    public sealed class FluentProvider : IFileTransferProvider
    {
        readonly bool lowLevel;
        public FluentProvider(bool lowLevel) => this.lowLevel = lowLevel;

        public async Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            var port = s.Port ?? s.FtpPort;
            s.ValidateConnection(password, port);
            var client = new AsyncFtpClient(s.Host, s.User, password, port);
            try
            {
                var config = client.Config;
                config.DataConnectionType = FtpDataConnectionType.PASV;
                config.ConnectTimeout = config.ReadTimeout = s.TimeoutMs;
                config.DataConnectionConnectTimeout = config.DataConnectionReadTimeout = s.TimeoutMs;
                config.UploadDataType = config.DownloadDataType = FtpDataType.Binary;
                config.DisconnectWithQuit = true;
                await client.Connect(token).ConfigureAwait(false);
                return new Session(client, lowLevel);
            }
            catch { client.Dispose(); throw; }
        }

        sealed class Session : FileTransferBase
        {
            readonly AsyncFtpClient client;
            readonly bool lowLevel;
            internal Session(AsyncFtpClient client, bool lowLevel)
            {
                this.client = client;
                this.lowLevel = lowLevel;
            }

            protected override async Task SendAsync(Stream source, string path, CancellationToken token)
            {
                if (lowLevel)
                {
                    using (var output = await client.OpenWrite(path, FtpDataType.Binary, -1L, token)
                        .ConfigureAwait(false))
                        await source.CopyToAsync(output, 81920, token).ConfigureAwait(false);

                    // Consume the final control reply before issuing another command.
                    var reply = await client.GetReply(token).ConfigureAwait(false);
                    if (reply.Code != "226" && reply.Code != "250")
                        throw new IOException("FTP completion failed: " + reply.Code);
                    return;
                }
                var status = await client.UploadStream(source, path, FtpRemoteExists.NoCheck, false, null, token)
                    .ConfigureAwait(false);
                if (status != FtpStatus.Success) throw new IOException("FTP upload failed: " + status);
            }

            protected override async Task ReceiveAsync(string path, Stream destination, CancellationToken token)
            {
                if (!await client.DownloadStream(destination, path, 0, null, token).ConfigureAwait(false))
                    throw new IOException("FTP download failed.");
            }

            protected override void Close()
            {
                try { client.Disconnect(CancellationToken.None).GetAwaiter().GetResult(); }
                finally { client.Dispose(); }
            }
        }
    }
}
