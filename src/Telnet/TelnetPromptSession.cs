using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace KnowledgeCommunication.Telnet
{
    // One interactive shell. The caller owns and disposes the underlying client.
    public sealed class TelnetPromptSession
    {
        public const string Prompt = "__READY__> ";
        // Adjacent quoted strings form one shell word. Even a fragmented input
        // echo cannot contain the complete prompt during setup.
        public const string Setup = "export PS1='__READY__''> '";
        readonly TelnetClient client;

        TelnetPromptSession(TelnetClient client)
        {
            this.client = client;
        }

        public static async Task<TelnetPromptSession> OpenAsync(TelnetClient client,
            int timeoutMs = 5000, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            var session = new TelnetPromptSession(client);
            await session.ExchangeAsync(Setup, timeoutMs, cancellationToken).ConfigureAwait(false);
            return session;
        }

        public async Task<TelnetPromptResult> ExecuteAsync(string command, int timeoutMs = 5000,
            bool stripEcho = true, CancellationToken cancellationToken = default(CancellationToken))
        {
            TelnetClient.CheckLine(command);
            string raw = await ExchangeAsync(command, timeoutMs, cancellationToken).ConfigureAwait(false);
            return new TelnetPromptResult(raw, command, stripEcho);
        }

        Task<string> ExchangeAsync(string line, int timeoutMs, CancellationToken token)
        {
            return client.Run(async () =>
            {
                client.RequireLogin();
                await client.SendLine(line).ConfigureAwait(false);
                client.NotifySent(line);
                return await client.Receive(
                    s => s.EndsWith(Prompt, StringComparison.Ordinal), true, Prompt.Length)
                    .ConfigureAwait(false);
            }, timeoutMs, token);
        }
    }

    public sealed class TelnetPromptResult
    {
        public string RawLog { get; }
        public string[] Output { get; }

        public TelnetPromptResult(string raw, string command, bool stripEcho)
        {
            if (raw == null || !raw.EndsWith(TelnetPromptSession.Prompt, StringComparison.Ordinal))
                throw new ArgumentException("Missing shell prompt.", nameof(raw));
            RawLog = raw;
            string body = raw.Substring(0, raw.Length - TelnetPromptSession.Prompt.Length);
            var lines = new List<string>();
            using (var reader = new StringReader(body))
            {
                string line;
                bool first = true;
                while ((line = reader.ReadLine()) != null)
                {
                    if (!first || !stripEcho || line != command) lines.Add(line);
                    first = false;
                }
            }
            Output = lines.ToArray();
        }
    }
}
