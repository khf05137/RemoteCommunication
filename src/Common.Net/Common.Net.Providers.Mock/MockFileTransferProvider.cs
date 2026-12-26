using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net.Providers
{
    /// <summary>ローカルフォルダーをリモート側に見立て、実際のファイル入出力で転送を模擬します。</summary>
    public sealed class MockFileTransferProvider : IFileTransferProvider
    {
        /// <summary>設定ファイルの場所を基準に MockRoot を解決し、既存のフォルダーを転送先として開きます。</summary>
        public Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(s.MockRoot)) throw new ArgumentException("MockRoot is required.");
            var path = Path.GetFullPath(Path.Combine(s.ConfigurationDirectory ??
                AppDomain.CurrentDomain.BaseDirectory, s.MockRoot));
            if (!Directory.Exists(path)) throw new DirectoryNotFoundException(path);
            return Task.FromResult<IFileTransfer>(new Session(path));
        }

        /// <summary>指定されたルート配下で、アップロードとダウンロードをローカルコピーとして実行します。</summary>
        sealed class Session : FileTransferBase
        {
            readonly string root;

            /// <summary>リモートのルートに対応するローカルフォルダーの絶対パスを保持します。</summary>
            internal Session(string root) => this.root = root;

            /// <summary>パスの各要素を検査し、親ディレクトリへの移動や再解析ポイントを拒否してローカルパスを組み立てます。</summary>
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

            /// <summary>入力を一時ファイルに書き込み、完了後に模擬転送先へ反映します。</summary>
            protected override Task SendAsync(Stream source, string path, CancellationToken token)
                => WriteFileAsync(Resolve(path), (output, ct) => source.CopyToAsync(output, 81920, ct), token);

            /// <summary>模擬転送元のファイルを読み取り、出力ストリームへコピーします。</summary>
            protected override async Task ReceiveAsync(string path, Stream destination, CancellationToken token)
            {
                using (var input = File.OpenRead(Resolve(path)))
                    await input.CopyToAsync(destination, 81920, token).ConfigureAwait(false);
            }

            /// <summary>ファイルは転送ごとに閉じるため、セッション終了時の追加処理はありません。</summary>
            protected override void Close() { }
        }
    }
}
