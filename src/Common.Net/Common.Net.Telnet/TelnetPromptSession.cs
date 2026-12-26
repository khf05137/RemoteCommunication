using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net
{
    /// <summary>
    /// 固定プロンプトを応答の終端とする対話型シェルです。クライアントの破棄は呼び出し側が行います。
    /// </summary>
    public sealed class TelnetPromptSession
    {
        /// <summary>
        /// 応答の末尾で照合する固定プロンプトです。末尾の空白も判定に含めます。
        /// </summary>
        public const string Prompt = "__READY__> ";

        /// <summary>
        /// 入力エコーをプロンプトと誤認しないよう、引用符で文字列を分けて PS1 を設定するコマンドです。
        /// </summary>
        public const string Setup = "export PS1='__READY__''> '";
        readonly TelnetClient client;

        /// <summary>
        /// 以降のコマンド送受信に使う Telnet クライアントを保持します。
        /// </summary>
        /// <param name="client">呼び出し側が管理するログイン済みの Telnet クライアント。</param>
        TelnetPromptSession(TelnetClient client)
        {
            this.client = client;
        }

        /// <summary>
        /// ログイン済みのシェルで PS1 を変更し、固定プロンプトの受信を確認してからセッションを返します。
        /// </summary>
        /// <param name="client">呼び出し側が管理するログイン済みの Telnet クライアント。</param>
        /// <param name="timeoutMs">処理の制限時間（ミリ秒）。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>指定した接続を使用する固定プロンプト方式のセッション。</returns>
        public static async Task<TelnetPromptSession> OpenAsync(TelnetClient client,
            int timeoutMs = 5000, CancellationToken cancellationToken = default(CancellationToken))
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            var session = new TelnetPromptSession(client);
            await session.ExchangeAsync(Setup, timeoutMs, cancellationToken).ConfigureAwait(false);
            return session;
        }

        /// <summary>
        /// 1 行のコマンドを送信し、プロンプトを除いた出力行と元の受信ログを返します。
        /// </summary>
        /// <param name="command">実行する 1 行のコマンド。</param>
        /// <param name="timeoutMs">コマンドの送信から応答の受信までの制限時間（ミリ秒）。</param>
        /// <param name="stripEcho">応答の先頭行がコマンドと一致する場合に、その行を出力から除くときは true。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>整形した出力行と、固定プロンプトを含む受信ログを保持する実行結果。</returns>
        public async Task<TelnetPromptResult> ExecuteAsync(string command, int timeoutMs = 5000,
            bool stripEcho = true, CancellationToken cancellationToken = default(CancellationToken))
        {
            TelnetClient.CheckLine(command);
            string raw = await ExchangeAsync(command, timeoutMs, cancellationToken).ConfigureAwait(false);
            return new TelnetPromptResult(raw, command, stripEcho);
        }

        /// <summary>
        /// 送信した行を通知し、受信文字列の末尾が固定プロンプトと一致するまで待ちます。
        /// </summary>
        /// <param name="line">行末を含まない送信文字列。</param>
        /// <param name="timeoutMs">処理の制限時間（ミリ秒）。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>末尾の固定プロンプトを含む応答全体。</returns>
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

    /// <summary>
    /// 固定プロンプトまでの応答と、その応答から抽出した出力行を保持します。
    /// </summary>
    public sealed class TelnetPromptResult
    {
        public string RawLog { get; } // 末尾の固定プロンプトを含む受信文字列
        public string[] Output { get; } // 固定プロンプトと、設定に応じてコマンドエコーを除いた出力行

        /// <summary>
        /// 末尾のプロンプトを確認して出力を行に分割し、指定時はコマンドと一致する先頭行を除きます。
        /// </summary>
        /// <param name="raw">シェルから受信した応答全体。</param>
        /// <param name="command">応答の先頭行と照合する送信済みのコマンド。</param>
        /// <param name="stripEcho">応答の先頭行がコマンドと一致する場合に、その行を出力から除くときは true。</param>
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
