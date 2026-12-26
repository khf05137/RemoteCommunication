using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace KnowledgeCommunication.Telnet
{
    // One instance owns one interactive POSIX shell session.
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

        public event Action<string> LogReceived;
        public event Action<string> CommandSent;

        public TelnetClient(Encoding encoding = null, int maxResponseChars = 4194304)
        {
            if (maxResponseChars <= 0) throw new ArgumentOutOfRangeException(nameof(maxResponseChars));
            this.encoding = encoding ?? new UTF8Encoding(false);
            protocol = new TelnetProtocol(this.encoding, buffer.Length);
            maxChars = maxResponseChars;
        }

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

        Task<string> ReadPrompt(string pattern)
        {
            var regex = new Regex(pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            return Receive(regex.IsMatch, false);
        }

        internal void RequireLogin()
        {
            if (!ready) throw new InvalidOperationException("Login first.");
        }

        internal void NotifySent(string line) => CommandSent?.Invoke(line);

        // Send only the supplied line and the Telnet line ending.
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

        // One decoded chunk, not necessarily a complete line.
        public Task<string> ReadAsync(int timeoutMs = 30000,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            return Run(() => Receive(_ => true, true), timeoutMs, cancellationToken);
        }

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

        internal static void CheckLine(string value)
        {
            if (value == null || value.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0)
                throw new ArgumentException("Expected a single line.");
        }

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

        // Negotiation replies and user data must not interleave on the wire.
        async Task WriteBytes(byte[] bytes)
        {
            await wire.WaitAsync().ConfigureAwait(false);
            try { await stream.WriteAsync(bytes, 0, bytes.Length).ConfigureAwait(false); }
            finally { wire.Release(); }
        }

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

        // Framework NetworkStream does not reliably interrupt pending reads on cancellation.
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

        public void Dispose()
        {
            closed = true;
            tcp.Close();
        }
    }
}
