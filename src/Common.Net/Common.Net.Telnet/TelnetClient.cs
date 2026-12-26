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
    /// <summary>1 本の TCP 接続で Telnet のオプション交渉、ログイン、文字列の送受信を行います。</summary>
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

        /// <summary>ログ出力が有効な受信処理で、デコードした文字列を受信単位で通知します。</summary>
        public event Action<string> LogReceived;

        /// <summary>行の送信後にコマンドを通知します。ログイン時のユーザー名とパスワードは通知しません。</summary>
        public event Action<string> CommandSent;

        /// <summary>文字コードと 1 応答の最大文字数を指定します。文字コードの既定値は UTF-8 です。</summary>
        public TelnetClient(Encoding encoding = null, int maxResponseChars = 4194304)
        {
            if (maxResponseChars <= 0) throw new ArgumentOutOfRangeException(nameof(maxResponseChars));
            this.encoding = encoding ?? new UTF8Encoding(false);
            protocol = new TelnetProtocol(this.encoding, buffer.Length);
            maxChars = maxResponseChars;
        }

        /// <summary>TCP 接続を開き、双方向のバイナリ伝送を要求して Telnet の交渉を開始します。</summary>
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

        /// <summary>ユーザー名とパスワードを順に送信し、指定したプロンプトを受信すると true を返します。</summary>
        /// <remarks>認証失敗の応答を検出した場合は接続を閉じて false を返します。タイムアウト時は例外になります。</remarks>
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

        /// <summary>大文字と小文字を区別せずに認証用プロンプトを待ち、受信内容はログに通知しません。</summary>
        Task<string> ReadPrompt(string pattern)
        {
            var regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            return Receive(regex.IsMatch, false);
        }

        /// <summary>ログインが完了していなければコマンドの実行を拒否します。</summary>
        internal void RequireLogin()
        {
            if (!ready) throw new InvalidOperationException("Login first.");
        }

        /// <summary>送信したコマンドを CommandSent の購読者に通知します。</summary>
        internal void NotifySent(string line) => CommandSent?.Invoke(line);

        /// <summary>指定した 1 行に Telnet の行末を付けて送信します。応答は待ちません。</summary>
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

        /// <summary>次に文字として読み取れた受信データを返します。行の途中で分割されることがあります。</summary>
        public Task<string> ReadAsync(int timeoutMs = 30000,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            return Run(() => Receive(_ => true, true), timeoutMs, cancellationToken);
        }

        /// <summary>1 行送信し、受信文字列が終端の正規表現に一致するまでの応答を返します。</summary>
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

        /// <summary>null または改行文字や NUL 文字を含む文字列を拒否し、送信内容を 1 行に制限します。</summary>
        internal static void CheckLine(string value)
        {
            if (value == null || value.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0)
                throw new ArgumentException("Expected a single line.");
        }

        /// <summary>バイナリモードに応じて行末を選択し、データ中の IAC バイトを二重化して送信します。</summary>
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

        /// <summary>交渉への応答とユーザーデータが混在しないよう、書き込みを直列化します。</summary>
        async Task WriteBytes(byte[] bytes)
        {
            await wire.WaitAsync().ConfigureAwait(false);
            try { await stream.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false); }
            finally { wire.Release(); }
        }

        /// <summary>Telnet 制御情報を処理し、完了条件を満たすまで文字列を蓄積します。</summary>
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

        /// <summary>排他制御を取得してから処理時間を計測し、実行中のキャンセルやタイムアウトでは接続を閉じます。</summary>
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

        /// <summary>TCP 接続を閉じ、待機中の送受信を終了させます。</summary>
        public void Dispose()
        {
            closed = true;
            tcp.Close();
        }
    }
}
