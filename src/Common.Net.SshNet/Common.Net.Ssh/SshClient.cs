using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Renci.SshNet;

namespace Common.Net
{
    /// <summary>
    /// 対話型 SSH シェルから受け取った応答と、そこから抽出した出力行を保持します。
    /// </summary>
    public sealed class SshCommandResult
    {
        public string[] Output { get; } // 固定プロンプトと、設定に応じてコマンドエコーを除いた出力行
        public string RawLog { get; } // 末尾の固定プロンプトを含む受信文字列

        /// <summary>
        /// 整形済みの出力行と元の受信文字列を対にして保持します。
        /// </summary>
        /// <param name="output">応答から取り出した出力行。</param>
        /// <param name="rawLog">整形前の受信ログ。</param>
        internal SshCommandResult(string[] output, string rawLog)
        {
            Output = output;
            RawLog = rawLog;
        }
    }

    /// <summary>
    /// SSH 接続ごとに対話型の POSIX シェルを開き、コマンド間で作業ディレクトリなどの状態を維持します。
    /// </summary>
    public sealed class SshClient : IDisposable
    {
        readonly Renci.SshNet.SshClient client;
        readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        readonly byte[] buffer = new byte[4096];
        const string Prompt = "__READY__> ";
        ShellStream stream;
        int closed;

        /// <summary>
        /// SSH.NET クライアントを受け取り、シェルと接続の寿命を管理します。
        /// </summary>
        /// <param name="client">シェルの作成に使用する SSH.NET クライアント。</param>
        SshClient(Renci.SshNet.SshClient client) => this.client = client;

        /// <summary>
        /// ホスト鍵の SHA-256 指紋を照合して接続し、応答の終端を判定するための固定プロンプトを設定します。
        /// </summary>
        /// <param name="host">接続先のホスト名または IP アドレス。</param>
        /// <param name="user">認証に使用するユーザー名。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="hostKeySha256">信頼できる経路で確認したサーバーのホスト鍵の SHA-256 指紋。SHA256: 接頭辞は省略できます。</param>
        /// <param name="port">接続先の TCP ポート番号。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>固定プロンプトを設定した SSH クライアント。</returns>
        /// <remarks>
        /// シェルの初期化に失敗した場合も接続を破棄します。
        /// </remarks>
        public static async Task<SshClient> OpenAsync(string host, string user, string password,
            string hostKeySha256, int port = 22, CancellationToken token = default)
        {
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user))
                throw new ArgumentException("Host and User are required.");
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (port < 1 || port > 65535) throw new ArgumentOutOfRangeException(nameof(port));
            token.ThrowIfCancellationRequested();
            var client = new Renci.SshNet.SshClient(host, port, user, password);
            var shell = new SshClient(client);
            try
            {
                SshHostKey.Require(client, hostKeySha256);
                client.ConnectionInfo.Timeout = TimeSpan.FromSeconds(15);
                await client.ConnectAsync(token).ConfigureAwait(false);
                shell.stream = await Task.Run(() => client.CreateShellStream("dumb", 512, 24, 0, 0, 4096),
                    token).ConfigureAwait(false);
                await shell.Exchange("export PS1='__READY__''> '", 10000, token).ConfigureAwait(false);
                return shell;
            }
            catch { shell.Dispose(); throw; }
        }

        /// <summary>
        /// 1 行のコマンドを順番に実行し、固定プロンプトまでの応答を返します。
        /// </summary>
        /// <param name="command">実行する 1 行のコマンド。</param>
        /// <param name="timeoutMs">コマンドの送信から応答の受信までの制限時間（ミリ秒）。</param>
        /// <param name="stripEcho">応答の先頭行がコマンドと一致する場合に、その行を出力から除くときは true。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>整形した出力行と、固定プロンプトを含む受信ログを保持する実行結果。</returns>
        /// <remarks>
        /// stripEcho が有効な場合、先頭行がコマンドと一致するときだけ出力から除外します。実行中のタイムアウトやキャンセルで接続は閉じます。
        /// </remarks>
        public async Task<SshCommandResult> ExecuteAsync(string command, int timeoutMs = 10000,
            bool stripEcho = true, CancellationToken token = default)
        {
            if (command == null || command.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0)
                throw new ArgumentException("Expected a single line.", nameof(command));
            if (timeoutMs <= 0) throw new ArgumentOutOfRangeException(nameof(timeoutMs));
            await gate.WaitAsync(token).ConfigureAwait(false);
            try
            {
                if (closed != 0) throw new ObjectDisposedException(nameof(SshClient));
                var raw = await Exchange(command, timeoutMs, token).ConfigureAwait(false);
                var lines = new List<string>();
                using (var reader = new StringReader(raw.Substring(0, raw.Length - Prompt.Length)))
                {
                    var first = true;
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (!first || !stripEcho || line != command) lines.Add(line);
                        first = false;
                    }
                }
                return new SshCommandResult(lines.ToArray(), raw);
            }
            catch { Dispose(); throw; }
            finally { gate.Release(); }
        }

        /// <summary>
        /// 1 行送信し、UTF-8 の文字境界を保ちながら固定プロンプトが末尾に現れるまで読み取ります。
        /// </summary>
        /// <param name="line">行末を含まない送信文字列。</param>
        /// <param name="ms">コマンドの応答を待つ制限時間（ミリ秒）。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>末尾の固定プロンプトを含む応答全体。</returns>
        async Task<string> Exchange(string line, int ms, CancellationToken token)
        {
            using (var limit = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                limit.CancelAfter(ms);
                try
                {
                    using (limit.Token.Register(stream.Dispose))
                    {
                        return await Task.Run(() =>
                        {
                            stream.Write(line + "\n");
                            stream.Flush();
                            var text = new StringBuilder();
                            var decoder = Encoding.UTF8.GetDecoder();
                            var chars = new char[Encoding.UTF8.GetMaxCharCount(buffer.Length)];
                            while (true)
                            {
                                int n = stream.Read(buffer, 0, buffer.Length);
                                limit.Token.ThrowIfCancellationRequested();
                                if (n == 0) throw new EndOfStreamException("SSH shell closed.");
                                text.Append(chars, 0, decoder.GetChars(buffer, 0, n, chars, 0));
                                if (text.Length > 4194304) throw new InvalidDataException("Response too large.");
                                if (text.Length >= Prompt.Length &&
                                    text.ToString(text.Length - Prompt.Length, Prompt.Length) == Prompt)
                                    return text.ToString();
                            }
                        }, limit.Token).ConfigureAwait(false);
                    }
                }
                catch (Exception ex)
                {
                    token.ThrowIfCancellationRequested();
                    if (limit.IsCancellationRequested) throw new TimeoutException("SSH timeout.", ex);
                    throw;
                }
            }
        }

        /// <summary>
        /// シェルストリームを閉じ、SSH 接続を解放します。
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref closed, 1) != 0) return;
            try { stream?.Dispose(); }
            finally { client.Dispose(); }
        }
    }
}
