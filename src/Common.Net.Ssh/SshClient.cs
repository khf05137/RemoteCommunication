using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Renci.SshNet;

namespace Common.Net
{
    public sealed class SshCommandResult
    {
        public string[] Output { get; }
        public string RawLog { get; }

        internal SshCommandResult(string[] output, string rawLog)
        {
            Output = output;
            RawLog = rawLog;
        }
    }

    // One interactive POSIX shell per connection.
    public sealed class SshClient : IDisposable
    {
        readonly Renci.SshNet.SshClient client;
        readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        readonly byte[] buffer = new byte[4096];
        const string Prompt = "__READY__> ";
        ShellStream stream;
        int closed;

        SshClient(Renci.SshNet.SshClient client) => this.client = client;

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

        public void Dispose()
        {
            if (Interlocked.Exchange(ref closed, 1) != 0) return;
            try { stream?.Dispose(); }
            finally { client.Dispose(); }
        }
    }
}
