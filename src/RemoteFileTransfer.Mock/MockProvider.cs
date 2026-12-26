using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;

namespace RemoteFileTransfer.Mock
{
    public sealed class MockProvider : IFileTransferProvider
    {
        public Task<IFileTransfer> OpenAsync(TransferSettings s, string password, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(s.MockRoot)) throw new ArgumentException("MockRoot is required.");
            var path = Path.GetFullPath(Path.Combine(s.ConfigurationDirectory ??
                AppDomain.CurrentDomain.BaseDirectory, s.MockRoot));
            if (!Directory.Exists(path)) throw new DirectoryNotFoundException(path);
            return Task.FromResult<IFileTransfer>(new Session(path));
        }

        sealed class Session : FileTransferBase
        {
            readonly string root;
            internal Session(string root) => this.root = root;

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

            protected override Task SendAsync(Stream source, string path, CancellationToken token)
                => WriteFileAsync(Resolve(path), (output, ct) => source.CopyToAsync(output, 81920, ct), token);

            protected override async Task ReceiveAsync(string path, Stream destination, CancellationToken token)
            {
                using (var input = File.OpenRead(Resolve(path)))
                    await input.CopyToAsync(destination, 81920, token).ConfigureAwait(false);
            }

            protected override void Close() { }
        }
    }
}
