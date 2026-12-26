using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace Common.Net.Providers
{
    /// <summary>
    /// 共通のファイル処理を利用して転送プロバイダーのセッションを実装するための基底クラスです。
    /// </summary>
    public abstract class FileTransferBase : FileTransferClient, IFileTransfer { }

    /// <summary>
    /// ファイル転送クライアントを IFileTransfer として利用できるようにします。
    /// </summary>
    public sealed class FileTransferAdapter : IFileTransfer
    {
        readonly FileTransferClient client;

        /// <summary>
        /// 指定したクライアントの所有権を引き受けます。
        /// </summary>
        /// <param name="client">処理を委譲するクライアント。アダプターの破棄時に一緒に破棄されます。</param>
        public FileTransferAdapter(FileTransferClient client)
            => this.client = client ?? throw new System.ArgumentNullException(nameof(client));

        /// <summary>
        /// ローカルファイルからリモートファイルへの転送をクライアントに委譲します。
        /// </summary>
        /// <param name="localPath">転送元のローカルファイルのパス。</param>
        /// <param name="remotePath">転送先のリモートファイルのパス。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>アップロードの完了を表すタスク。</returns>
        public Task UploadAsync(string localPath, string remotePath, CancellationToken token = default)
            => client.UploadAsync(localPath, remotePath, token);

        /// <summary>
        /// リモートファイルからローカルファイルへの転送をクライアントに委譲します。
        /// </summary>
        /// <param name="remotePath">転送元のリモートファイルのパス。</param>
        /// <param name="localPath">転送先のローカルファイルのパス。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>ダウンロードの完了を表すタスク。</returns>
        public Task DownloadAsync(string remotePath, string localPath, CancellationToken token = default)
            => client.DownloadAsync(remotePath, localPath, token);

        /// <summary>
        /// アダプターが所有する転送クライアントを破棄します。
        /// </summary>
        public void Dispose() => client.Dispose();
    }
}
