using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace Common.Net.Providers
{
    /// <summary>
    /// 1 つのセッションでファイルを送受信するための共通インターフェースです。
    /// </summary>
    public interface IFileTransfer : IDisposable
    {
        /// <summary>
        /// ローカルファイルを、ファイル名を含むリモートパスへ送信します。
        /// </summary>
        /// <param name="localPath">転送元のローカルファイルのパス。</param>
        /// <param name="remotePath">転送先のリモートファイルのパス。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>アップロードの完了を表すタスク。</returns>
        Task UploadAsync(string localPath, string remotePath, CancellationToken token = default(CancellationToken));

        /// <summary>
        /// リモートファイルを、ファイル名を含むローカルパスへ保存します。
        /// </summary>
        /// <param name="remotePath">転送元のリモートファイルのパス。</param>
        /// <param name="localPath">転送先のローカルファイルのパス。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>ダウンロードの完了を表すタスク。</returns>
        Task DownloadAsync(string remotePath, string localPath, CancellationToken token = default(CancellationToken));
    }

    /// <summary>
    /// 転送方式ごとに接続済みのファイル転送セッションを生成します。
    /// </summary>
    public interface IFileTransferProvider
    {
        /// <summary>
        /// 接続設定とパスワードを使ってセッションを開きます。使用後は呼び出し側で破棄します。
        /// </summary>
        /// <param name="settings">転送方式と接続先の設定。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>ファイルを送受信できる転送セッション。</returns>
        Task<IFileTransfer> OpenAsync(TransferSettings settings, string password, CancellationToken token);
    }

    /// <summary>
    /// 転送方式の選択、接続先、認証とモックの設定を XML の Transfer 要素に対応付けます。
    /// </summary>
    [XmlRoot("Transfer")]
    public sealed class TransferSettings
    {
        [XmlAttribute] public string Protocol { get; set; } // 転送方式の短縮指定（FTP、SCP、Mock）。Assembly・Type と併用不可
        [XmlAttribute] public string Assembly { get; set; } // 転送プロバイダーを含む DLL のファイル名
        [XmlAttribute] public string Type { get; set; } // IFileTransferProvider を実装するクラスの完全修飾名
        public string Host { get; set; } // 接続先のホスト名または IP アドレス
        public string User { get; set; } // 認証に使用するユーザー名
        public int? Port { get; set; } // 指定時に FtpPort・ScpPort より優先する接続先ポート
        public int FtpPort { get; set; } = 21; // FTP の既定ポート
        public bool KeepAlive { get; set; } = true; // 同じ FTP セッション内で制御接続を再利用するかどうか
        public int ScpPort { get; set; } = 22; // SCP の既定ポート
        public int TimeoutMs { get; set; } = 30000; // FTP の要求、SCP の接続と転送に適用する制限時間（ミリ秒）
        public string HostKeySha256 { get; set; } // SCP で照合するサーバーのホスト鍵の SHA-256 指紋
        public string MockRoot { get; set; } // 転送先を模擬する既存のローカルフォルダー
        [XmlIgnore] public string ConfigurationDirectory { get; private set; } // 設定ファイルを読み込んだフォルダー。相対パスの基準
        [XmlAnyElement] public XmlElement[] Options { get; set; } // 独自プロバイダーに渡す追加の XML 要素

        /// <summary>
        /// DTD を禁止して XML を読み込み、相対パスの基準となる設定ファイルの場所を記録します。
        /// </summary>
        /// <param name="path">読み込む XML 設定ファイルのパス。</param>
        /// <returns>設定ファイルの格納先を記録した接続設定。</returns>
        public static TransferSettings Load(string path)
        {
            var full = Path.GetFullPath(path);
            using (var reader = XmlReader.Create(full, new XmlReaderSettings
                { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
            {
                var value = (TransferSettings)new XmlSerializer(typeof(TransferSettings)).Deserialize(reader);
                value.ConfigurationDirectory = Path.GetDirectoryName(full);
                return value;
            }
        }

        /// <summary>
        /// ホスト名とユーザー名が空でないこと、パスワードが null でないこと、ポート範囲と制限時間を検査します。
        /// </summary>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="port">接続先の TCP ポート番号。</param>
        public void ValidateConnection(string password, int port)
        {
            if (string.IsNullOrWhiteSpace(Host) || string.IsNullOrWhiteSpace(User))
                throw new ArgumentException("Host and User are required.");
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (port < 1 || port > 65535 || TimeoutMs <= 0)
                throw new ArgumentException("Invalid port or timeout.");
        }
    }
}
