using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net
{
    /// <summary>
    /// 1 本の TCP 接続で Telnet のオプション交渉、ログイン、文字列の送受信を行います。
    /// </summary>
    public sealed class TelnetClient : IDisposable
    {
        readonly TcpClient tcp = new TcpClient();
        readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        readonly SemaphoreSlim writeGate = new SemaphoreSlim(1, 1);
        readonly SemaphoreSlim wire = new SemaphoreSlim(1, 1);
        readonly Encoding encoding;
        readonly byte[] buffer = new byte[4096];
        readonly TelnetProtocol protocol;
        readonly int maxChars;
        NetworkStream stream;
        volatile bool closed;
        bool ready;

        /// <summary>
        /// ログ出力が有効な受信処理で、デコードした文字列を受信単位で通知します。
        /// </summary>
        public event Action<string> LogReceived;

        /// <summary>
        /// 行の送信後にコマンドを通知します。ログイン時のユーザー名とパスワードは通知しません。
        /// </summary>
        public event Action<string> CommandSent;

        /// <summary>
        /// 文字コードと 1 応答の最大文字数を指定します。文字コードの既定値は UTF-8 です。
        /// </summary>
        /// <param name="encoding">送受信に使用する文字コード。null の場合は UTF-8。</param>
        /// <param name="maxResponseChars">1 回の応答として蓄積できる最大文字数。</param>
        public TelnetClient(Encoding encoding = null, int maxResponseChars = 4194304)
        {
            if (maxResponseChars <= 0) throw new ArgumentOutOfRangeException(nameof(maxResponseChars));
            this.encoding = encoding ?? new UTF8Encoding(false);
            protocol = new TelnetProtocol(this.encoding, buffer.Length);
            maxChars = maxResponseChars;
        }

        /// <summary>
        /// TCP 接続を開き、双方向のバイナリ伝送を要求して Telnet の交渉を開始します。
        /// </summary>
        /// <param name="host">接続先のホスト名または IP アドレス。</param>
        /// <param name="port">接続先の TCP ポート番号。</param>
        /// <param name="timeoutMs">処理の制限時間（ミリ秒）。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>TCP 接続後、最初の交渉要求を送信すると完了するタスク。</returns>
        public async Task ConnectAsync(string host, int port, int timeoutMs = 10000,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            await Run(async () =>
            {
                if (stream != null) throw new InvalidOperationException("Already connected.");
                await tcp.ConnectAsync(host, port).ConfigureAwait(false);
                stream = tcp.GetStream();
                await stream.WriteAsync(new byte[] {255, 251, 0, 255, 253, 0}, 0, 6).ConfigureAwait(false);
                return true;
            }, timeoutMs, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// ユーザー名とパスワードを順に送信し、指定したプロンプトを受信すると true を返します。
        /// </summary>
        /// <param name="username">ログイン時に送信するユーザー名。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="prompt">ログイン成功時に応答の末尾に現れるプロンプト文字列。</param>
        /// <param name="timeoutMs">ログイン処理全体の制限時間（ミリ秒）。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>ログイン成功時は true、認証失敗を検出した場合は false。</returns>
        /// <remarks>
        /// 認証失敗の応答を検出した場合は接続を閉じて false を返します。タイムアウト時は例外になります。
        /// </remarks>
        public Task<bool> LoginAsync(string username, string password, string prompt = "$",
            int timeoutMs = 15000, CancellationToken cancellationToken = default(CancellationToken))
        {
            CheckLine(username);
            CheckLine(password);
            if (string.IsNullOrWhiteSpace(prompt)) throw new ArgumentException(nameof(prompt));
            return Run(async () =>
            {
                if (stream == null || ready) throw new InvalidOperationException("Connect first.");
                await ReadPrompt(@"login:[ \t]*\z").ConfigureAwait(false);
                await SendLine(username).ConfigureAwait(false);
                await ReadPrompt(@"password:[ \t]*\z").ConfigureAwait(false);
                await SendLine(password).ConfigureAwait(false);
                var ok = new Regex(Regex.Escape(prompt) + @"[ \t]*\z");
                var failed = new Regex(@"(?i)login incorrect|authentication failure|login:[ \t]*\z");
                string response = await Receive(s => ok.IsMatch(s) || failed.IsMatch(s), false)
                    .ConfigureAwait(false);
                ready = ok.IsMatch(response) && !failed.IsMatch(response);
                if (!ready) Dispose();
                return ready;
            }, timeoutMs, cancellationToken);
        }

        /// <summary>
        /// 大文字と小文字を区別せずに認証用プロンプトを待ち、受信内容はログに通知しません。
        /// </summary>
        /// <param name="pattern">認証プロンプトを検出する正規表現のパターン。</param>
        /// <returns>認証プロンプトを含む受信文字列。</returns>
        Task<string> ReadPrompt(string pattern)
        {
            var regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            return Receive(regex.IsMatch, false);
        }

        /// <summary>
        /// ログインが完了していなければコマンドの実行を拒否します。
        /// </summary>
        internal void RequireLogin()
        {
            if (!ready) throw new InvalidOperationException("Login first.");
        }

        /// <summary>
        /// 送信したコマンドを CommandSent の購読者に通知します。
        /// </summary>
        /// <param name="line">購読者に通知する送信済みのコマンド。</param>
        internal void NotifySent(string line) => CommandSent?.Invoke(line);

        /// <summary>
        /// 指定した 1 行に Telnet の行末を付けて送信します。応答は待ちません。
        /// </summary>
        /// <param name="line">行末を含まない送信文字列。</param>
        /// <param name="timeoutMs">処理の制限時間（ミリ秒）。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>指定した行を送信すると完了するタスク。</returns>
        public Task WriteLineAsync(string line, int timeoutMs = 5000,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            CheckLine(line);
            return Run(async () =>
            {
                if (stream == null) throw new InvalidOperationException("Connect first.");
                await SendLine(line).ConfigureAwait(false);
                NotifySent(line);
                return true;
            }, timeoutMs, cancellationToken, writeGate);
        }

        /// <summary>
        /// 次に文字として読み取れた受信データを返します。行の途中で分割されることがあります。
        /// </summary>
        /// <param name="timeoutMs">処理の制限時間（ミリ秒）。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>今回読み取れた文字列。行単位とは限りません。</returns>
        public Task<string> ReadAsync(int timeoutMs = 30000,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            return Run(() => Receive(_ => true, true), timeoutMs, cancellationToken);
        }

        /// <summary>
        /// 1 行送信し、受信文字列が終端の正規表現に一致するまでの応答を返します。
        /// </summary>
        /// <param name="line">行末を含まない送信文字列。</param>
        /// <param name="terminator">受信を終了する条件を表す正規表現。</param>
        /// <param name="timeoutMs">コマンドの送信から応答の受信までの制限時間（ミリ秒）。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>終端の正規表現に一致した受信分を含む応答全体。</returns>
        public Task<string> SendLineAndReadUntilAsync(string line, Regex terminator,
            int timeoutMs = 5000, CancellationToken cancellationToken = default(CancellationToken))
        {
            CheckLine(line);
            if (terminator == null) throw new ArgumentNullException(nameof(terminator));
            return Run(async () =>
            {
                if (stream == null) throw new InvalidOperationException("Connect first.");
                await SendLine(line).ConfigureAwait(false);
                NotifySent(line);
                return await Receive(terminator.IsMatch, true).ConfigureAwait(false);
            }, timeoutMs, cancellationToken);
        }

        /// <summary>
        /// null または改行文字や NUL 文字を含む文字列を拒否し、送信内容を 1 行に制限します。
        /// </summary>
        /// <param name="value">送信前に検査する文字列。</param>
        internal static void CheckLine(string value)
        {
            if (value == null || value.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0)
                throw new ArgumentException("Expected a single line.");
        }

        /// <summary>
        /// バイナリモードに応じて行末を選択し、データ中の IAC バイトを二重化して送信します。
        /// </summary>
        /// <param name="line">行末を含まない送信文字列。</param>
        /// <returns>行末まで送信すると完了するタスク。</returns>
        internal Task SendLine(string line)
        {
            var bytes = new List<byte>();
            foreach (byte b in encoding.GetBytes(line + (protocol.Binary ? "\r" : "\r\n")))
            {
                bytes.Add(b);
                if (b == 255) bytes.Add(b);
            }
            return WriteBytes(bytes.ToArray());
        }

        /// <summary>
        /// 交渉への応答とユーザーデータが混在しないよう、書き込みを直列化します。
        /// </summary>
        /// <param name="bytes">順序を保って書き込むバイト列。</param>
        /// <returns>バイト列を書き込むと完了するタスク。</returns>
        async Task WriteBytes(byte[] bytes)
        {
            await wire.WaitAsync().ConfigureAwait(false);
            try { await stream.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false); }
            finally { wire.Release(); }
        }

        /// <summary>
        /// Telnet 制御情報を処理し、完了条件を満たすまで文字列を蓄積します。
        /// </summary>
        /// <param name="complete">受信文字列から応答の完了を判定する関数。</param>
        /// <param name="log">受信した文字列を LogReceived に通知するときは true。</param>
        /// <param name="overlap">完了判定で前回の受信分から再検査する末尾の文字数。負数なら全文を検査します。</param>
        /// <returns>完了条件を満たすまでに蓄積した応答全体。</returns>
        /// <remarks>
        /// overlap が非負の場合、完了判定には前回までの末尾の指定文字数と今回の受信分だけを渡します。戻り値は応答全体です。
        /// </remarks>
        internal async Task<string> Receive(Func<string, bool> complete, bool log, int overlap = -1)
        {
            if (stream == null) throw new InvalidOperationException("Connect first.");
            var text = new StringBuilder();
            var reply = new List<byte>();
            while (true)
            {
                int n = await stream.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
                if (n == 0) throw new EndOfStreamException("Telnet peer closed.");
                reply.Clear();
                string chunk = protocol.Decode(buffer, n, reply);
                if (reply.Count != 0)
                    await WriteBytes(reply.ToArray()).ConfigureAwait(false);
                if (chunk.Length == 0) continue;
                if (log) LogReceived?.Invoke(chunk);
                if (text.Length + chunk.Length > maxChars)
                    throw new InvalidDataException("Response limit exceeded.");
                text.Append(chunk);
                int offset = overlap < 0 ? 0 : Math.Max(0, text.Length - chunk.Length - overlap);
                if (complete(text.ToString(offset, text.Length - offset))) return text.ToString();
            }
        }

        /// <summary>
        /// 排他制御を取得してから処理時間を計測し、実行中のキャンセルやタイムアウトでは接続を閉じます。
        /// </summary>
        /// <typeparam name="T">非同期処理が返す結果の型。</typeparam>
        /// <param name="operation">排他制御の取得後に実行する非同期処理。</param>
        /// <param name="timeoutMs">処理の制限時間（ミリ秒）。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <param name="operationGate">処理の排他制御に使うセマフォ。null の場合は既定のセマフォを使います。</param>
        /// <returns>指定した非同期処理の実行結果。</returns>
        internal async Task<T> Run<T>(Func<Task<T>> operation, int timeoutMs, CancellationToken token,
            SemaphoreSlim operationGate = null)
        {
            if (timeoutMs <= 0) throw new ArgumentOutOfRangeException(nameof(timeoutMs));
            var mutex = operationGate ?? gate;
            await mutex.WaitAsync(token).ConfigureAwait(false);
            try
            {
                if (closed) throw new ObjectDisposedException(nameof(TelnetClient));
                using (var limit = CancellationTokenSource.CreateLinkedTokenSource(token))
                {
                    limit.CancelAfter(timeoutMs);
                    try
                    {
                        T result;
                        // .NET Framework では読み取り待ちを確実に中断するため、キャンセル時に接続を閉じる。
                        using (limit.Token.Register(Dispose))
                            result = await operation().ConfigureAwait(false);
                        limit.Token.ThrowIfCancellationRequested();
                        return result;
                    }
                    catch (Exception ex)
                    {
                        Dispose();
                        token.ThrowIfCancellationRequested();
                        if (limit.IsCancellationRequested) throw new TimeoutException("Telnet timeout.", ex);
                        throw;
                    }
                }
            }
            finally { mutex.Release(); }
        }

        /// <summary>
        /// TCP 接続を閉じ、待機中の送受信を終了させます。
        /// </summary>
        public void Dispose()
        {
            closed = true;
            tcp.Close();
        }
    }
}
