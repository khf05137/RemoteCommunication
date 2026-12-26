using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace Common.Net.Providers
{
    /// <summary>SSH の対話型シェルを共通のシェルインターフェースで提供します。</summary>
    public sealed class SshProvider : IRemoteShellProvider
    {
        /// <summary>Port を SshPort より優先し、ホスト鍵を照合してコマンドを実行できる状態にします。</summary>
        public async Task<IRemoteShell> OpenAsync(RemoteSettings s, string password, CancellationToken token)
        {
            var client = await SshClient.OpenAsync(s.Host, s.User, password, s.HostKeySha256,
                s.Port ?? s.SshPort, token).ConfigureAwait(false);
            return new Session(client, s.StripEcho);
        }

        /// <summary>SSH 接続を保持し、クライアント固有の応答を共通の実行結果に変換します。</summary>
        sealed class Session : IRemoteShell
        {
            readonly SshClient client;
            readonly bool stripEcho;

            /// <summary>接続済みクライアントの所有権を引き受け、エコーの除去設定を保持します。</summary>
            internal Session(SshClient client, bool stripEcho)
            {
                this.client = client;
                this.stripEcho = stripEcho;
            }

            /// <summary>同じシェルでコマンドを実行し、出力行と加工前の応答を返します。</summary>
            public async Task<CommandResult> ExecuteAsync(string command, int timeoutMs, CancellationToken token)
            {
                var result = await client.ExecuteAsync(command, timeoutMs, stripEcho, token).ConfigureAwait(false);
                return new CommandResult(result.Output, result.RawLog);
            }

            /// <summary>セッションが所有する SSH クライアントを破棄します。</summary>
            public void Dispose() => client.Dispose();
        }
    }
}
