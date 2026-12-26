using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace Common.Net.Providers.FileTransfer
{
    public sealed class FtpProvider : IFileTransferProvider
    {
        public async Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            var client = await FtpClient.OpenAsync(s.Host, s.User, password,
                s.Port ?? s.FtpPort, s.TimeoutMs, s.KeepAlive, token).ConfigureAwait(false);
            return new FileTransferAdapter(client);
        }
    }
}
