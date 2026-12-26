using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net.Providers
{
    /// <summary>
    /// ローカルフォルダーをリモート側に見立て、実際のファイル入出力で転送を模擬します。
    /// </summary>
    public sealed class MockFileTransferProvider : IFileTransferProvider
    {
        /// <summary>
        /// 設定ファイルの場所を基準に MockRoot を解決し、既存のフォルダーを転送先として開きます。
        /// </summary>
        /// <param name="s">模擬転送先のフォルダーと相対パスの基準を含む設定。</param>
        /// <param name="password">モックでは使用しません。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>ファイルを送受信できる転送セッション。</returns>
        public Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(s.MockRoot)) throw new ArgumentException("MockRoot is required.");
            var path = Path.GetFullPath(Path.Combine(s.ConfigurationDirectory ??
                AppDomain.CurrentDomain.BaseDirectory, s.MockRoot));
            if (!Directory.Exists(path)) throw new DirectoryNotFoundException(path);
            return Task.FromResult<IFileTransfer>(new Session(path));
        }

        /// <summary>
        /// 指定されたルート配下で、アップロードとダウンロードをローカルコピーとして実行します。
        /// </summary>
        sealed class Session : FileTransferBase
        {
            readonly string root;

            /// <summary>
            /// リモートのルートに対応するローカルフォルダーの絶対パスを保持します。
            /// </summary>
            /// <param name="root">リモート側に見立てる既存のローカルフォルダーの絶対パス。</param>
            internal Session(string root) => this.root = root;

            /// <summary>
            /// パスの各要素を検査し、親ディレクトリへの移動や再解析ポイントを拒否してローカルパスを組み立てます。
            /// </summary>
            /// <param name="path">模擬ルートを基準に解決するリモートパス。</param>
            /// <returns>模擬ルート配下のローカルファイルのパス。</returns>
            string Resolve(string path)
            {
                var current = root;
                foreach (var part in path.TrimStart('/').Split('/'))
                {
                    if (part.Length == 0 || part == "." || part == ".." || part.Contains(":") ||
                        part.TrimEnd(' ', '.') != part || part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                        throw new ArgumentException("Invalid mock path.");
                    current = Path.Combine(current, part);
                    if ((Directory.Exists(current) || File.Exists(current)) &&
                        (File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                        throw new IOException("Links are not supported.");
                }
                return current;
            }

            /// <summary>
            /// 入力を一時ファイルに書き込み、完了後に模擬転送先へ反映します。
            /// </summary>
            /// <param name="source">送信するデータを読み取るストリーム。</param>
            /// <param name="path">ファイル名を含むリモートパス。</param>
            /// <param name="token">処理のキャンセルを通知するトークン。</param>
            /// <returns>データ送信の完了を表すタスク。</returns>
            protected override Task SendAsync(Stream source, string path, CancellationToken token)
                => WriteFileAsync(Resolve(path), (output, ct) => source.CopyToAsync(output, 81920, ct), token);

            /// <summary>
            /// 模擬転送元のファイルを読み取り、出力ストリームへコピーします。
            /// </summary>
            /// <param name="path">ファイル名を含むリモートパス。</param>
            /// <param name="destination">受信したデータを書き込むストリーム。</param>
            /// <param name="token">処理のキャンセルを通知するトークン。</param>
            /// <returns>受信データをストリームに書き終えると完了するタスク。</returns>
            protected override async Task ReceiveAsync(string path, Stream destination, CancellationToken token)
            {
                using (var input = File.OpenRead(Resolve(path)))
                    await input.CopyToAsync(destination, 81920, token).ConfigureAwait(false);
            }

            /// <summary>
            /// ファイルは転送ごとに閉じるため、セッション終了時の追加処理はありません。
            /// </summary>
            protected override void Close() { }
        }
    }
}
