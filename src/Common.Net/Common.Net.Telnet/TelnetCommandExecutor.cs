using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net
{
    /// <summary>
    /// 開始・終了マーカーで区切ったコマンドの出力、終了コード、受信ログを保持します。
    /// </summary>
    public sealed class TelnetCommandResult
    {
        public int ExitCode { get; } // シェルが終了マーカーに付加したコマンドの終了コード
        public bool Success => ExitCode == 0; // 終了コードが 0 なら true
        public string[] Output { get; } // マーカー間から取り出したコマンドの出力行
        public string RawLog { get; } // マーカーやコマンドエコーを含む受信文字列

        /// <summary>
        /// マーカー間の文字列を行に分割し、終了コードと元のログを保持します。
        /// </summary>
        /// <param name="code">シェルが返したコマンドの終了コード。</param>
        /// <param name="text">開始・終了マーカーを取り除いた出力文字列。</param>
        /// <param name="raw">シェルから受信した応答全体。</param>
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

    /// <summary>
    /// POSIX シェル上で一意のマーカーを使い、信頼できるコマンドの出力と終了コードを取得します。
    /// </summary>
    public sealed class TelnetCommandExecutor
    {
        readonly TelnetClient client;

        /// <summary>
        /// 呼び出し側が所有する Telnet クライアントを使ってコマンド実行の準備をします。
        /// </summary>
        /// <param name="client">呼び出し側が管理するログイン済みの Telnet クライアント。</param>
        public TelnetCommandExecutor(TelnetClient client)
        {
            this.client = client ?? throw new ArgumentNullException(nameof(client));
        }

        /// <summary>
        /// ログイン済みのシェルで 1 行を実行し、終了マーカーまでの応答から結果を取り出します。
        /// </summary>
        /// <param name="command">実行する 1 行のコマンド。</param>
        /// <param name="timeoutMs">コマンドの送信から応答の受信までの制限時間（ミリ秒）。</param>
        /// <param name="includeStandardError">標準エラー出力も応答に含めるときは true。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>終了コード、出力行、マーカー付きの受信ログを保持する実行結果。</returns>
        /// <remarks>
        /// 入力はシェルの eval で実行されます。信頼できるコマンドだけを渡してください。既定では標準エラー出力を破棄します。
        /// </remarks>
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
                // 入力エコーに完全なマーカーが現れないよう、識別子を printf の引数として渡す。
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
                // コマンド自身の出力は残し、printf が補った末尾の改行だけを取り除く。
                output = Regex.Replace(output, @"\r?\n\z", "");
                return new TelnetCommandResult(int.Parse(last.Groups[1].Value), output, raw);
            }, timeoutMs, cancellationToken);
        }

    }
}
