using System;
using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;
using KnowledgeCommunication.Telnet;

namespace RemoteShell.Telnet
{
    public sealed class TelnetProvider : ShellProviderBase
    {
        protected override Session CreateSession() => new TelnetSession();

        sealed class TelnetSession : Session
        {
            readonly TelnetClient client = new TelnetClient();
            TelnetPromptSession shell;
            public override async Task Connect(RemoteSettings s, string password, CancellationToken token)
            {
                await client.ConnectAsync(s.Host, s.Port ?? s.TelnetPort, 10000, token).ConfigureAwait(false);
                if (!await client.LoginAsync(s.User, password, s.LoginPrompt, 15000, token).ConfigureAwait(false))
                    throw new UnauthorizedAccessException("Telnet login failed.");
                shell = await TelnetPromptSession.OpenAsync(client, 10000, token).ConfigureAwait(false);
            }
            protected override async Task<CommandResult> Run(string command, int ms, CancellationToken token)
            {
                var result = await shell.ExecuteAsync(command, ms, StripEcho, token).ConfigureAwait(false);
                return new CommandResult(result.Output, result.RawLog);
            }
            protected override void Close() => client.Dispose();
        }
    }
}
