using System;
using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Renci.SshNet;

namespace RemoteShell.Ssh
{
    public sealed class SshProvider : ShellProviderBase
    {
        protected override Session CreateSession() => new SshSession();

        sealed class SshSession : Session
        {
            SshClient client;
            ShellStream stream;
            readonly byte[] buffer = new byte[4096];
            const string Prompt = "__READY__> ";

            public override async Task Connect(RemoteSettings s, string password, CancellationToken token)
            {
                var pin = s.HostKeySha256?.Trim();
                if (string.IsNullOrEmpty(pin)) throw new ArgumentException("HostKeySha256 is required.");
                if (pin.StartsWith("SHA256:", StringComparison.Ordinal)) pin = pin.Substring(7);
                pin = pin.TrimEnd('=');
                client = new SshClient(s.Host, s.Port ?? s.SshPort, s.User, password);
                client.ConnectionInfo.Timeout = TimeSpan.FromSeconds(15);
                client.HostKeyReceived += (sender, e) =>
                    e.CanTrust = string.Equals(e.FingerPrintSHA256, pin, StringComparison.Ordinal);
                await client.ConnectAsync(token).ConfigureAwait(false);
                stream = await Task.Run(() => client.CreateShellStream("dumb", 512, 24, 0, 0, 4096),
                    token).ConfigureAwait(false);
                await Exchange("export PS1='__READY__''> '", 10000, token).ConfigureAwait(false);
            }

            protected override async Task<CommandResult> Run(string command, int ms, CancellationToken token)
            {
                var raw = await Exchange(command, ms, token).ConfigureAwait(false);
                var lines = new List<string>();
                using (var reader = new StringReader(raw.Substring(0, raw.Length - Prompt.Length)))
                {
                    var first = true;
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (!first || !StripEcho || line != command) lines.Add(line);
                        first = false;
                    }
                }
                return new CommandResult(lines.ToArray(), raw);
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

            protected override void Close()
            {
                try { stream?.Dispose(); }
                finally { client?.Dispose(); }
            }
        }
    }
}
