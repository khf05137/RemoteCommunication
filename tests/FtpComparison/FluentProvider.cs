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
                return new Session(client);
            }
            catch { client.Dispose(); throw; }
        }

        sealed class Session : FileTransferBase
        {
            readonly AsyncFtpClient client;
            internal Session(AsyncFtpClient client) => this.client = client;

            protected override async Task SendAsync(Stream source, string path, CancellationToken token)
            {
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
