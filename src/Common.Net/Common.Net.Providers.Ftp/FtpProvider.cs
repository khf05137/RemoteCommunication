using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace Common.Net.Providers
{
    /// <summary>FTP クライアントを共通のファイル転送インターフェースで提供します。</summary>
    public sealed class FtpProvider : IFileTransferProvider
    {
        /// <summary>Port を FtpPort より優先し、設定した制限時間と接続の再利用方針でログインします。</summary>
        public async Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            var client = await FtpClient.OpenAsync(s.Host, s.User, password,
                s.Port ?? s.FtpPort, s.TimeoutMs, s.KeepAlive, token).ConfigureAwait(false);
            return new FileTransferAdapter(client);
        }
    }
}
