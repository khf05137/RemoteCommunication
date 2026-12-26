using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Common.Net.Providers
{
    /// <summary>
    /// 接続済みのシェルでコマンドを実行するための共通インターフェースです。
    /// </summary>
    public interface IRemoteShell : IDisposable
    {
        /// <summary>
        /// コマンドを実行し、出力行と受信ログを返します。制限時間はミリ秒で指定します。
        /// </summary>
        /// <param name="command">実行する 1 行のコマンド。</param>
        /// <param name="timeoutMs">コマンドの送信から応答の受信までの制限時間（ミリ秒）。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>コマンドの出力行と受信ログを含む実行結果。</returns>
        Task<CommandResult> ExecuteAsync(string command, int timeoutMs = 10000,
            CancellationToken cancellationToken = default(CancellationToken));
    }

    /// <summary>
    /// シェルの実行結果を、利用しやすい出力行と受信ログの両方で保持します。
    /// </summary>
    public sealed class CommandResult
    {
        public string[] Output { get; } // プロバイダーが応答から取り出した出力行
        public string RawLog { get; } // プロバイダーが返す受信ログ。省略時は空文字列

        /// <summary>
        /// 出力行と受信ログを保持します。どちらも null は指定できません。
        /// </summary>
        /// <param name="output">応答から取り出した出力行。</param>
        /// <param name="rawLog">整形前の受信ログ。</param>
        public CommandResult(string[] output, string rawLog = "")
        {
            Output = output ?? throw new ArgumentNullException(nameof(output));
            RawLog = rawLog ?? throw new ArgumentNullException(nameof(rawLog));
        }
    }

    /// <summary>
    /// シェルの選択、接続先、認証とモックの設定を XML の Remote 要素に対応付けます。
    /// </summary>
    [XmlRoot("Remote")]
    public sealed class RemoteSettings
    {
        [XmlAttribute] public string Protocol { get; set; } // 通信方式の短縮指定（Telnet、SSH、Mock）。Assembly・Type と併用不可
        public string Host { get; set; } // 接続先のホスト名または IP アドレス
        [XmlAttribute] public string Assembly { get; set; } // シェルプロバイダーを含む DLL のファイル名
        [XmlAttribute] public string Type { get; set; } // IRemoteShellProvider を実装するクラスの完全修飾名
        public int? Port { get; set; } // 指定時に TelnetPort・SshPort より優先する接続先ポート
        public string DataSource { get; set; } // モック応答を定義した外部 XML のパス。Replies と併用不可
        [XmlIgnore] public string ConfigurationDirectory { get; private set; } // 設定ファイルを読み込んだフォルダー。相対パスの基準
        [XmlAnyElement] public XmlElement[] Options { get; set; } // 独自プロバイダーに渡す追加の XML 要素
        public string User { get; set; } // 認証に使用するユーザー名
        public int TelnetPort { get; set; } = 23; // Telnet の既定ポート
        public int SshPort { get; set; } = 22; // SSH の既定ポート
        public string LoginPrompt { get; set; } = "$"; // Telnet のログイン成功を判定するシェルプロンプトの末尾文字列
        public string HostKeySha256 { get; set; } // SSH で照合するサーバーのホスト鍵の SHA-256 指紋
        public bool StripEcho { get; set; } = true; // 応答の先頭行が送信コマンドと一致するときに出力から除くかどうか

        [XmlElement("Reply")] public MockReply[] Replies { get; set; } // 設定内に直接記述するコマンド別のモック応答

        /// <summary>
        /// DTD を禁止して XML を読み込み、相対パスの基準となる設定ファイルの場所を記録します。
        /// </summary>
        /// <param name="path">読み込む XML 設定ファイルのパス。</param>
        /// <returns>設定ファイルの格納先を記録した接続設定。</returns>
        public static RemoteSettings Load(string path)
        {
            using (var reader = XmlReader.Create(path, new XmlReaderSettings
                { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
            {
                var settings = (RemoteSettings)new XmlSerializer(typeof(RemoteSettings)).Deserialize(reader);
                settings.ConfigurationDirectory = Path.GetDirectoryName(Path.GetFullPath(path));
                return settings;
            }
        }
    }

    /// <summary>
    /// モックシェルで 1 つのコマンドに対応する出力行とログを定義します。
    /// </summary>
    public sealed class MockReply
    {
        [XmlAttribute] public string Command { get; set; } // 応答の検索に使うコマンド全文。大文字と小文字を区別
        [XmlElement("Line")] public string[] Lines { get; set; } // コマンドに対して返す出力行。省略時は空の配列
        public string RawLog { get; set; } // 模擬受信ログ。省略時は出力行を LF で連結
    }

    /// <summary>
    /// 通信方式ごとに接続済みのシェルを生成します。
    /// </summary>
    public interface IRemoteShellProvider
    {
        /// <summary>
        /// 接続設定とパスワードを使ってシェルを開きます。使用後は呼び出し側で破棄します。
        /// </summary>
        /// <param name="settings">シェルの通信方式と接続先の設定。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>コマンドを実行できるシェルセッション。</returns>
        Task<IRemoteShell> OpenAsync(RemoteSettings settings, string password, CancellationToken token);
    }
}
