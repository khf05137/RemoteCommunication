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
    public sealed class TelnetCommandResult
    {
        public int ExitCode { get; }
        public bool Success => ExitCode == 0;
        public string[] Output { get; }
        public string RawLog { get; }

        internal TelnetCommandResult(int code, string text, string raw)
        {
            ExitCode = code;
            RawLog = raw;
            var lines = new List<string>();
            using (var reader = new StringReader(text))
            {
                string line;
                while ((line = reader.ReadLine()) != null) lines.Add(line);
            }
            Output = lines.ToArray();
        }
    }

    // Optional framing for trusted commands in a POSIX shell.
    public sealed class TelnetCommandExecutor
    {
        readonly TelnetClient client;

        public TelnetCommandExecutor(TelnetClient client)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
        }

        public Task<TelnetCommandResult> ExecuteAsync(string command, int timeoutMs = 5000,
            bool includeStandardError = false,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            TelnetClient.CheckLine(command);
            return client.Run(async () =>
            {
                client.RequireLogin();
                string id = Guid.NewGuid().ToString("N");
                string begin = "__BEGIN_" + id + "__";
                string end = "__END_" + id + "__";
                // The literal markers never appear in the echoed input line.
                string quoted = "'" + command.Replace("'", "'\\''") + "'";
                string line = "printf '\\n__BEGIN_%s__\\n' " + id +
                    "; eval " + quoted + (includeStandardError ? "" : " 2>/dev/null") +
                    "; printf '\\n__END_%s__:%d\\n' " + id + " \"$?\"";
                await client.SendLine(line).ConfigureAwait(false);
                client.NotifySent(command);
                var finish = new Regex("(?m)^" + end + @":([0-9]{1,3})\r?\n");
                string raw = await client.Receive(finish.IsMatch, true, 96).ConfigureAwait(false);
                Match first = Regex.Match(raw, "(?m)^" + begin + @"\r?\n");
                Match last = finish.Match(raw);
                int start = first.Index + first.Length;
                if (!first.Success || last.Index <= start)
                    throw new InvalidDataException("Missing command frame.");
                string output = raw.Substring(start, last.Index - start);
                // Remove only the extra separator emitted by printf.
                output = Regex.Replace(output, @"\r?\n\z", "");
                return new TelnetCommandResult(int.Parse(last.Groups[1].Value), output, raw);
            }, timeoutMs, cancellationToken);
        }

    }
}
