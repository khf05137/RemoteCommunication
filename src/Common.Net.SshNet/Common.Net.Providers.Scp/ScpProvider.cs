using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace Common.Net.Providers
{
    /// <summary>
    /// 接続設定から SCP クライアントを生成し、共通のファイル転送インターフェースで提供します。
    /// </summary>
    public sealed class ScpProvider : IFileTransferProvider
    {
        /// <summary>
        /// Port を ScpPort より優先し、ホスト鍵を照合して転送セッションを開きます。
        /// </summary>
        /// <param name="s">SCP の接続先、ホスト鍵の指紋、制限時間を含む設定。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>ファイルを送受信できる転送セッション。</returns>
        public async Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            var client = await ScpClient.OpenAsync(s.Host, s.User, password,
                s.HostKeySha256, s.Port ?? s.ScpPort, s.TimeoutMs, token).ConfigureAwait(false);
            return new FileTransferAdapter(client);
        }
    }
}
