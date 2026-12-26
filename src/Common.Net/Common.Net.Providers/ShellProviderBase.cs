using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net.Providers
{
    /// <summary>
    /// シェルの接続設定の検査、セッション生成と初期化失敗時の後始末を共通化します。
    /// </summary>
    public abstract class ShellProviderBase : IRemoteShellProvider
    {
        /// <summary>
        /// エコーの除去設定を反映して接続し、初期化に失敗した場合はセッションを破棄します。
        /// </summary>
        /// <param name="settings">シェルの通信方式と接続先の設定。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>コマンドを実行できるシェルセッション。</returns>
        public async Task<IRemoteShell> OpenAsync(RemoteSettings settings, string password,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(settings.Host) || string.IsNullOrWhiteSpace(settings.User))
                throw new ArgumentException("Host and User are required.");
            if (password == null) throw new ArgumentNullException(nameof(password));
            var session = CreateSession();
            try
            {
                session.StripEcho = settings.StripEcho;
                await session.Connect(settings, password, cancellationToken).ConfigureAwait(false);
                return session;
            }
            catch { session.Dispose(); throw; }
        }

        /// <summary>
        /// 通信方式に対応する未接続のセッションを生成します。
        /// </summary>
        /// <returns>接続前の新しいシェルセッション。</returns>
        protected abstract Session CreateSession();

        /// <summary>
        /// 1 接続内のコマンド実行を直列化し、実行中のエラーで接続を閉じる基底クラスです。
        /// </summary>
        protected abstract class Session : IRemoteShell
        {
            readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
            int closed;
            public bool StripEcho { get; internal set; } // コマンドエコーを出力から除くかどうか

            /// <summary>
            /// 指定した接続先で認証し、コマンドを実行できる状態にします。
            /// </summary>
            /// <param name="settings">シェルの通信方式と接続先の設定。</param>
            /// <param name="password">認証に使用するパスワード。</param>
            /// <param name="token">処理のキャンセルを通知するトークン。</param>
            /// <returns>シェルの接続と初期化の完了を表すタスク。</returns>
            public abstract Task Connect(RemoteSettings settings, string password, CancellationToken token);

            /// <summary>
            /// 排他制御下で 1 行のコマンドを実行し、ミリ秒単位の制限時間内に応答を取得します。
            /// </summary>
            /// <param name="command">実行する 1 行のコマンド。</param>
            /// <param name="ms">コマンドの応答を待つ制限時間（ミリ秒）。</param>
            /// <param name="token">処理のキャンセルを通知するトークン。</param>
            /// <returns>コマンドの出力行と受信ログを含む実行結果。</returns>
            protected abstract Task<CommandResult> Run(string command, int ms, CancellationToken token);

            /// <summary>
            /// 通信方式固有の接続資源を解放します。
            /// </summary>
            protected abstract void Close();

            /// <summary>
            /// コマンドと制限時間を検査し、先行する実行の完了を待ってから送信します。
            /// </summary>
            /// <param name="command">実行する 1 行のコマンド。</param>
            /// <param name="timeoutMs">コマンドの送信から応答の受信までの制限時間（ミリ秒）。</param>
            /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
            /// <returns>コマンドの出力行と受信ログを含む実行結果。</returns>
            /// <remarks>
            /// 実行中に例外が発生するとセッションを破棄します。順番待ちの間にキャンセルしても実行中のコマンドには影響しません。
            /// </remarks>
            public async Task<CommandResult> ExecuteAsync(string command, int timeoutMs,
                CancellationToken cancellationToken)
            {
                if (command == null || command.IndexOfAny(new[] { '\r', '\n', '\0' }) >= 0)
                    throw new ArgumentException("Expected a single line.", nameof(command));
                if (timeoutMs <= 0) throw new ArgumentOutOfRangeException(nameof(timeoutMs));
                await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
                try
                {
                    if (closed != 0) throw new ObjectDisposedException(nameof(IRemoteShell));
                    return await Run(command, timeoutMs, cancellationToken)
                        .ConfigureAwait(false);
                }
                catch { Dispose(); throw; }
                finally { gate.Release(); }
            }

            /// <summary>
            /// 初回の呼び出しでセッションを閉じ、以降の実行を禁止します。
            /// </summary>
            public void Dispose()
            {
                if (Interlocked.Exchange(ref closed, 1) == 0) Close();
            }
        }
    }
}
