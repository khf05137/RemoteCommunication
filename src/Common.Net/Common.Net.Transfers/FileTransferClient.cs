using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net
{
    /// <summary>
    /// ファイル名の検査、転送の直列化、ダウンロード完了時のファイル置換を共通化します。
    /// </summary>
    public abstract class FileTransferClient : IDisposable
    {
        /// <summary>
        /// ホスト名とユーザー名が空でないこと、パスワードが null でないこと、ポート範囲と制限時間を検査します。
        /// </summary>
        /// <param name="host">接続先のホスト名または IP アドレス。</param>
        /// <param name="user">認証に使用するユーザー名。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="port">接続先の TCP ポート番号。</param>
        /// <param name="timeoutMs">処理の制限時間（ミリ秒）。</param>
        protected static void ValidateConnection(string host, string user, string password, int port, int timeoutMs)
        {
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user))
                throw new ArgumentException("Host and User are required.");
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (port < 1 || port > 65535 || timeoutMs <= 0)
                throw new ArgumentException("Invalid port or timeout.");
        }

        readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        int closed;

        /// <summary>
        /// 入力ストリームを読み取り、通信方式に応じてリモートファイルに送信します。
        /// </summary>
        /// <param name="source">送信するデータを読み取るストリーム。</param>
        /// <param name="remotePath">転送先のリモートファイルのパス。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>データ送信の完了を表すタスク。</returns>
        protected abstract Task SendAsync(Stream source, string remotePath, CancellationToken token);

        /// <summary>
        /// リモートファイルを受信し、呼び出し側が用意したストリームへ書き込みます。
        /// </summary>
        /// <param name="remotePath">転送元のリモートファイルのパス。</param>
        /// <param name="destination">受信したデータを書き込むストリーム。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>受信データをストリームに書き終えると完了するタスク。</returns>
        protected abstract Task ReceiveAsync(string remotePath, Stream destination, CancellationToken token);

        /// <summary>
        /// 通信方式固有の接続資源を解放します。
        /// </summary>
        protected abstract void Close();

        /// <summary>
        /// ローカルファイルを指定したリモートファイルへ送信します。転送先のディレクトリは事前に作成してください。
        /// </summary>
        /// <param name="localPath">転送元のローカルファイルのパス。</param>
        /// <param name="remotePath">転送先のリモートファイルのパス。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>アップロードの完了を表すタスク。</returns>
        public Task UploadAsync(string localPath, string remotePath, CancellationToken token = default)
            => ExecuteAsync(localPath, remotePath, true, token);

        /// <summary>
        /// リモートファイルを受信し、転送が完了してからローカルの保存先に反映します。
        /// </summary>
        /// <param name="remotePath">転送元のリモートファイルのパス。</param>
        /// <param name="localPath">転送先のローカルファイルのパス。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>ダウンロードの完了を表すタスク。</returns>
        /// <remarks>
        /// 保存先の親ディレクトリは事前に作成してください。受信中に失敗した場合、既存ファイルは置き換えません。
        /// </remarks>
        public Task DownloadAsync(string remotePath, string localPath, CancellationToken token = default)
            => ExecuteAsync(localPath, remotePath, false, token);

        /// <summary>
        /// パスを検査し、同一クライアントの先行転送が完了してからファイルを開いて転送します。
        /// </summary>
        /// <param name="local">転送元または転送先のローカルファイルのパス。</param>
        /// <param name="remote">転送元または転送先のリモートファイルのパス。</param>
        /// <param name="upload">アップロードなら true、ダウンロードなら false。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>指定した方向へのファイル転送の完了を表すタスク。</returns>
        async Task ExecuteAsync(string local, string remote, bool upload, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(remote) || remote.EndsWith("/", StringComparison.Ordinal) ||
                remote.IndexOfAny(new[] { '\r', '\n', '\0', '\\' }) >= 0)
                throw new ArgumentException("Specify a remote file name.", nameof(remote));
            if (string.IsNullOrWhiteSpace(local)) throw new ArgumentException(nameof(local));
            var path = Path.GetFullPath(local);
            await gate.WaitAsync(token).ConfigureAwait(false);
            try
            {
                if (closed != 0) throw new ObjectDisposedException(GetType().Name);
                if (upload)
                {
                    using (var input = File.OpenRead(path))
                        await SendAsync(input, remote, token).ConfigureAwait(false);
                }
                else
                    await WriteFileAsync(path, (output, ct) => ReceiveAsync(remote, output, ct), token)
                        .ConfigureAwait(false);
            }
            finally { gate.Release(); }
        }

        /// <summary>
        /// 保存先と同じディレクトリの一時ファイルに書き込み、完了後に置換または移動します。
        /// </summary>
        /// <param name="path">書き込み完了後に反映するローカルファイルのパス。</param>
        /// <param name="write">一時ファイルのストリームとキャンセルトークンを受け取って書き込む非同期処理。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>一時ファイルの内容を保存先に反映すると完了するタスク。</returns>
        protected static async Task WriteFileAsync(string path, Func<Stream, CancellationToken, Task> write,
            CancellationToken token)
        {
            string temp = Path.Combine(Path.GetDirectoryName(path), Path.GetRandomFileName());
            var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            try
            {
                using (output) await write(output, token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally { File.Delete(temp); }
        }

        /// <summary>
        /// 初回の呼び出しで接続を解放し、以降の転送を禁止します。
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref closed, 1) == 0) Close();
        }
    }
}
