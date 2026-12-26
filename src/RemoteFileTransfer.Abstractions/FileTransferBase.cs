using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace KnowledgeCommunication
{
    public abstract class FileTransferBase : FileTransferClient, IFileTransfer { }

    public sealed class FileTransferAdapter : IFileTransfer
    {
        readonly FileTransferClient client;

        public FileTransferAdapter(FileTransferClient client)
            => this.client = client ?? throw new System.ArgumentNullException(nameof(client));

        public Task UploadAsync(string localPath, string remotePath, CancellationToken token = default)
            => client.UploadAsync(localPath, remotePath, token);

        public Task DownloadAsync(string remotePath, string localPath, CancellationToken token = default)
            => client.DownloadAsync(remotePath, localPath, token);

        public void Dispose() => client.Dispose();
    }
}
