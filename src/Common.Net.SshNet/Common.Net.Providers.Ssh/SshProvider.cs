using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace Common.Net.Providers
{
    /// <summary>
    /// SSH の対話型シェルを共通のシェルインターフェースで提供します。
    /// </summary>
    public sealed class SshProvider : IRemoteShellProvider
    {
        /// <summary>
        /// Port を SshPort より優先し、ホスト鍵を照合してコマンドを実行できる状態にします。
        /// </summary>
        /// <param name="s">SSH の接続先、ホスト鍵の指紋、エコー処理を含む設定。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>コマンドを実行できるシェルセッション。</returns>
        public async Task<IRemoteShell> OpenAsync(RemoteSettings s, string password, CancellationToken token)
        {
            var client = await SshClient.OpenAsync(s.Host, s.User, password, s.HostKeySha256,
                s.Port ?? s.SshPort, token).ConfigureAwait(false);
            return new Session(client, s.StripEcho);
        }

        /// <summary>
        /// SSH 接続を保持し、クライアント固有の応答を共通の実行結果に変換します。
        /// </summary>
        sealed class Session : IRemoteShell
        {
            readonly SshClient client;
            readonly bool stripEcho;

            /// <summary>
            /// 接続済みクライアントの所有権を引き受け、エコーの除去設定を保持します。
            /// </summary>
            /// <param name="client">セッションが所有する接続済みの SSH クライアント。</param>
            /// <param name="stripEcho">応答の先頭行がコマンドと一致する場合に、その行を出力から除くときは true。</param>
            internal Session(SshClient client, bool stripEcho)
            {
                this.client = client;
                this.stripEcho = stripEcho;
            }

            /// <summary>
            /// 同じシェルでコマンドを実行し、出力行と加工前の応答を返します。
            /// </summary>
            /// <param name="command">実行する 1 行のコマンド。</param>
            /// <param name="timeoutMs">コマンドの送信から応答の受信までの制限時間（ミリ秒）。</param>
            /// <param name="token">処理のキャンセルを通知するトークン。</param>
            /// <returns>コマンドの出力行と受信ログを含む実行結果。</returns>
            public async Task<CommandResult> ExecuteAsync(string command, int timeoutMs, CancellationToken token)
            {
                var result = await client.ExecuteAsync(command, timeoutMs, stripEcho, token).ConfigureAwait(false);
                return new CommandResult(result.Output, result.RawLog);
            }

            /// <summary>
            /// セッションが所有する SSH クライアントを破棄します。
            /// </summary>
            public void Dispose() => client.Dispose();
        }
    }
}
