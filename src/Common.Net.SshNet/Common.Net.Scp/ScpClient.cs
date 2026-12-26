using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Renci.SshNet;

namespace Common.Net
{
    /// <summary>1 つの SSH 接続で SCP によるファイルの送受信を順番に行います。</summary>
    public sealed class ScpClient : FileTransferClient
    {
        /// <summary>サーバーのホスト鍵を指定の SHA-256 指紋と照合し、パスワード認証で接続します。</summary>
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

        /// <summary>接続済みの SSH.NET クライアントを受け取り、切断まで管理します。</summary>
        ScpClient(Renci.SshNet.ScpClient client) => this.client = client;

        /// <summary>先頭がハイフンの相対パスに ./ を付け、オプションとして解釈されるのを防ぎます。</summary>
        static string FileName(string path) => path.StartsWith("-", StringComparison.Ordinal) ? "./" + path : path;

        /// <summary>入力ストリームの内容を指定したリモートファイルに送信します。</summary>
        protected override Task SendAsync(Stream source, string path, CancellationToken token)
            => RunAsync(() => client.Upload(source, FileName(path)), token);

        /// <summary>リモートファイルの内容を出力ストリームに書き込みます。</summary>
        protected override Task ReceiveAsync(string path, Stream destination, CancellationToken token)
            => RunAsync(() => client.Download(FileName(path), destination), token);

        /// <summary>SSH.NET の同期転送を別スレッドで実行し、キャンセル時は接続を閉じて中断します。</summary>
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

        /// <summary>SSH.NET クライアントを破棄して SCP 接続を閉じます。</summary>
        protected override void Close() => client.Dispose();
    }
}
