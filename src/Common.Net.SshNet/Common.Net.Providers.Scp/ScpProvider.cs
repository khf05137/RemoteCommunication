using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace Common.Net.Providers
{
    /// <summary>接続設定から SCP クライアントを生成し、共通のファイル転送インターフェースで提供します。</summary>
    public sealed class ScpProvider : IFileTransferProvider
    {
        /// <summary>Port を ScpPort より優先し、ホスト鍵を照合して転送セッションを開きます。</summary>
        public async Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            var client = await ScpClient.OpenAsync(s.Host, s.User, password,
                s.HostKeySha256, s.Port ?? s.ScpPort, s.TimeoutMs, token).ConfigureAwait(false);
            return new FileTransferAdapter(client);
        }
    }
}
