using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace Common.Net.Providers.FileTransfer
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
