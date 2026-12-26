using System;
using System.Threading;
using System.Threading.Tasks;
using Common.Net;

namespace Common.Net.Providers
{
    /// <summary>
    /// 固定プロンプトで応答の終端を判定する Telnet シェルを提供します。
    /// </summary>
    public sealed class TelnetProvider : ShellProviderBase
    {
        /// <summary>
        /// ログイン前の Telnet セッションを生成します。
        /// </summary>
        /// <returns>接続前の新しいシェルセッション。</returns>
        protected override Session CreateSession() => new TelnetSession();

        /// <summary>
        /// Telnet 接続とログイン後の対話型シェルをまとめて管理します。
        /// </summary>
        sealed class TelnetSession : Session
        {
            readonly TelnetClient client = new TelnetClient();
            TelnetPromptSession shell;

            /// <summary>
            /// 接続してログインプロンプトに応答し、認証成功後に固定プロンプトを設定します。
            /// </summary>
            /// <param name="s">Telnet の接続先、ユーザー名、ログインプロンプトを含む設定。</param>
            /// <param name="password">認証に使用するパスワード。</param>
            /// <param name="token">処理のキャンセルを通知するトークン。</param>
            /// <returns>シェルの接続と初期化の完了を表すタスク。</returns>
            public override async Task Connect(RemoteSettings s, string password, CancellationToken token)
            {
                await client.ConnectAsync(s.Host, s.Port ?? s.TelnetPort, 10000, token).ConfigureAwait(false);
                if (!await client.LoginAsync(s.User, password, s.LoginPrompt, 15000, token).ConfigureAwait(false))
                    throw new UnauthorizedAccessException("Telnet login failed.");
                shell = await TelnetPromptSession.OpenAsync(client, 10000, token).ConfigureAwait(false);
            }

            /// <summary>
            /// 1 行のコマンドを実行し、出力行と受信ログを共通の結果型に変換します。
            /// </summary>
            /// <param name="command">実行する 1 行のコマンド。</param>
            /// <param name="ms">コマンドの応答を待つ制限時間（ミリ秒）。</param>
            /// <param name="token">処理のキャンセルを通知するトークン。</param>
            /// <returns>コマンドの出力行と受信ログを含む実行結果。</returns>
            protected override async Task<CommandResult> Run(string command, int ms, CancellationToken token)
            {
                var result = await shell.ExecuteAsync(command, ms, StripEcho, token).ConfigureAwait(false);
                return new CommandResult(result.Output, result.RawLog);
            }

            /// <summary>
            /// セッションが所有する Telnet 接続を閉じます。
            /// </summary>
            protected override void Close() => client.Dispose();
        }
    }
}
