using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using System.IO;

namespace Common.Net.Providers
{
    /// <summary>
    /// コマンドごとに登録した応答を返すシェルを、ネットワーク接続なしで提供します。
    /// </summary>
    public sealed class MockShellProvider : IRemoteShellProvider
    {
        /// <summary>
        /// 設定内の応答一覧または DataSource の外部 XML から模擬シェルを生成します。
        /// </summary>
        /// <param name="settings">コマンド別の応答一覧または外部 XML の参照先を含む設定。</param>
        /// <param name="password">モックでは使用しません。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>コマンドを実行できるシェルセッション。</returns>
        public Task<IRemoteShell> OpenAsync(RemoteSettings settings, string password, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            var replies = settings.Replies;
            if (!string.IsNullOrWhiteSpace(settings.DataSource))
            {
                if (replies != null && replies.Length != 0)
                    throw new ArgumentException("Choose inline Reply or DataSource.");
                var path = Path.Combine(settings.ConfigurationDirectory ??
                    AppDomain.CurrentDomain.BaseDirectory, settings.DataSource);
                replies = RemoteSettings.Load(path).Replies;
            }
            return Task.FromResult<IRemoteShell>(new MockShell(replies));
        }

        /// <summary>
        /// コマンド文字列の完全一致で応答を選択する模擬シェルです。
        /// </summary>
        sealed class MockShell : IRemoteShell
        {
            readonly Dictionary<string, MockReply> replies =
                new Dictionary<string, MockReply>(StringComparer.Ordinal);
            volatile bool closed;

            /// <summary>
            /// コマンド名をキーに応答を登録し、空の名前や重複を拒否します。
            /// </summary>
            /// <param name="configured">コマンド別の応答一覧。null の場合は何も登録しません。</param>
            internal MockShell(MockReply[] configured)
            {
                foreach (var reply in configured ?? Array.Empty<MockReply>())
                {
                    if (reply == null || string.IsNullOrEmpty(reply.Command))
                        throw new ArgumentException("Reply requires a command.");
                    replies.Add(reply.Command, reply);
                }
            }

            /// <summary>
            /// 登録した出力行のコピーとログを返します。未登録のコマンドは例外になります。
            /// </summary>
            /// <param name="command">登録された応答を検索するコマンド全文。</param>
            /// <param name="timeoutMs">正の値で指定する制限時間（ミリ秒）。モックは待機せずに応答します。</param>
            /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
            /// <returns>コマンドの出力行と受信ログを含む実行結果。</returns>
            public Task<CommandResult> ExecuteAsync(string command, int timeoutMs, CancellationToken cancellationToken)
            {
                if (closed) throw new ObjectDisposedException(nameof(MockShell));
                if (timeoutMs <= 0) throw new ArgumentOutOfRangeException(nameof(timeoutMs));
                cancellationToken.ThrowIfCancellationRequested();
                if (!replies.TryGetValue(command, out var reply))
                    throw new InvalidOperationException("No mock reply for this command.");
                var lines = reply.Lines == null ? Array.Empty<string>() : (string[])reply.Lines.Clone();
                return Task.FromResult(new CommandResult(lines, reply.RawLog ?? string.Join("\n", lines)));
            }

            /// <summary>
            /// 模擬シェルを閉じ、以降のコマンド実行を禁止します。
            /// </summary>
            public void Dispose() => closed = true;
        }
    }
}
