using System.Threading;
using System.Threading.Tasks;
using Common.Net;
using KnowledgeCommunication;

namespace RemoteShell.Ssh
{
    public sealed class SshProvider : IRemoteShellProvider
    {
        public async Task<IRemoteShell> OpenAsync(RemoteSettings s, string password, CancellationToken token)
        {
            var client = await SshClient.OpenAsync(s.Host, s.User, password, s.HostKeySha256,
                s.Port ?? s.SshPort, token).ConfigureAwait(false);
            return new Session(client, s.StripEcho);
        }

        sealed class Session : IRemoteShell
        {
            readonly SshClient client;
            readonly bool stripEcho;

            internal Session(SshClient client, bool stripEcho)
            {
                this.client = client;
                this.stripEcho = stripEcho;
            }

            public async Task<CommandResult> ExecuteAsync(string command, int timeoutMs, CancellationToken token)
            {
                var result = await client.ExecuteAsync(command, timeoutMs, stripEcho, token).ConfigureAwait(false);
                return new CommandResult(result.Output, result.RawLog);
            }

            public void Dispose() => client.Dispose();
        }
    }
}
