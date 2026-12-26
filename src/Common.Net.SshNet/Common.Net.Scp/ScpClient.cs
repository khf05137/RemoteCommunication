using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Renci.SshNet;

namespace Common.Net
{
    /// <summary>
    /// 1 つの SSH 接続で SCP によるファイルの送受信を順番に行います。
    /// </summary>
    public sealed class ScpClient : FileTransferClient
    {
        /// <summary>
        /// サーバーのホスト鍵を指定の SHA-256 指紋と照合し、パスワード認証で接続します。
        /// </summary>
        /// <param name="host">接続先のホスト名または IP アドレス。</param>
        /// <param name="user">認証に使用するユーザー名。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="hostKeySha256">信頼できる経路で確認したサーバーのホスト鍵の SHA-256 指紋。SHA256: 接頭辞は省略できます。</param>
        /// <param name="port">接続先の TCP ポート番号。</param>
        /// <param name="timeoutMs">接続および各転送に適用する制限時間（ミリ秒）。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>認証済みの SCP クライアント。</returns>
        /// <remarks>
        /// timeoutMs は接続と各転送に適用されます。転送中にキャンセルした場合は接続を開き直してください。
        /// </remarks>
        public static async Task<ScpClient> OpenAsync(string host, string user, string password,
            string hostKeySha256, int port = 22, int timeoutMs = 30000,
            CancellationToken token = default)
        {
            ValidateConnection(host, user, password, port, timeoutMs);
            token.ThrowIfCancellationRequested();
            var client = new Renci.SshNet.ScpClient(host, port, user, password, RemotePathTransformation.ShellQuote);
            try
            {
                SshHostKey.Require(client, hostKeySha256);
                client.ConnectionInfo.Timeout = client.OperationTimeout = TimeSpan.FromMilliseconds(timeoutMs);
                await client.ConnectAsync(token).ConfigureAwait(false);
                return new ScpClient(client);
            }
            catch { client.Dispose(); throw; }
        }

        readonly Renci.SshNet.ScpClient client;

        /// <summary>
        /// 接続済みの SSH.NET クライアントを受け取り、切断まで管理します。
        /// </summary>
        /// <param name="client">接続済みの SSH.NET SCP クライアント。</param>
        ScpClient(Renci.SshNet.ScpClient client) => this.client = client;

        /// <summary>
        /// 先頭がハイフンの相対パスに ./ を付け、オプションとして解釈されるのを防ぎます。
        /// </summary>
        /// <param name="path">ファイル名を含むリモートパス。</param>
        /// <returns>オプションと誤認されないよう調整したパス。</returns>
        static string FileName(string path) => path.StartsWith("-", StringComparison.Ordinal) ? "./" + path : path;

        /// <summary>
        /// 入力ストリームの内容を指定したリモートファイルに送信します。
        /// </summary>
        /// <param name="source">送信するデータを読み取るストリーム。</param>
        /// <param name="path">ファイル名を含むリモートパス。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>データ送信の完了を表すタスク。</returns>
        protected override Task SendAsync(Stream source, string path, CancellationToken token)
            => RunAsync(() => client.Upload(source, FileName(path)), token);

        /// <summary>
        /// リモートファイルの内容を出力ストリームに書き込みます。
        /// </summary>
        /// <param name="path">ファイル名を含むリモートパス。</param>
        /// <param name="destination">受信したデータを書き込むストリーム。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>受信データをストリームに書き終えると完了するタスク。</returns>
        protected override Task ReceiveAsync(string path, Stream destination, CancellationToken token)
            => RunAsync(() => client.Download(FileName(path), destination), token);

        /// <summary>
        /// SSH.NET の同期転送を別スレッドで実行し、キャンセル時は接続を閉じて中断します。
        /// </summary>
        /// <param name="operation">別スレッドで実行する SCP の同期転送処理。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>SCP 転送の完了を表すタスク。</returns>
        async Task RunAsync(Action operation, CancellationToken token)
        {
            // SSH.NET の同期転送を中断するには接続を閉じる必要がある。
            try
            {
                using (token.Register(Dispose))
                    await Task.Run(operation, token).ConfigureAwait(false);
            }
            catch
            {
                token.ThrowIfCancellationRequested();
                throw;
            }
            token.ThrowIfCancellationRequested();
        }

        /// <summary>
        /// SSH.NET クライアントを破棄して SCP 接続を閉じます。
        /// </summary>
        protected override void Close() => client.Dispose();
    }
}
