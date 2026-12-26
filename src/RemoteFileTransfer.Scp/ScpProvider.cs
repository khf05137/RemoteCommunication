using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;
using Common.Net;

namespace RemoteFileTransfer.Scp
{
    public sealed class ScpProvider : IFileTransferProvider
    {
        public async Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            var client = await ScpClient.OpenAsync(s.Host, s.User, password,
                s.HostKeySha256, s.Port ?? s.ScpPort, s.TimeoutMs, token).ConfigureAwait(false);
            return new FileTransferAdapter(client);
        }
    }
}
