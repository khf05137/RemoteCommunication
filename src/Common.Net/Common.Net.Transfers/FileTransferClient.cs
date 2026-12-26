using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net
{
    public abstract class FileTransferClient : IDisposable
    {
        protected static void ValidateConnection(string host, string user, string password, int port, int timeoutMs)
        {
            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(user))
                throw new ArgumentException("Host and User are required.");
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (port < 1 || port > 65535 || timeoutMs <= 0)
                throw new ArgumentException("Invalid port or timeout.");
        }

        readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
        int closed;

        protected abstract Task SendAsync(Stream source, string remotePath, CancellationToken token);
        protected abstract Task ReceiveAsync(string remotePath, Stream destination, CancellationToken token);
        protected abstract void Close();

        public Task UploadAsync(string localPath, string remotePath, CancellationToken token = default)
            => ExecuteAsync(localPath, remotePath, true, token);

        public Task DownloadAsync(string remotePath, string localPath, CancellationToken token = default)
            => ExecuteAsync(localPath, remotePath, false, token);

        async Task ExecuteAsync(string local, string remote, bool upload, CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(remote) || remote.EndsWith("/", StringComparison.Ordinal) ||
                remote.IndexOfAny(new[] { '\r', '\n', '\0', '\\' }) >= 0)
                throw new ArgumentException("Specify a remote file name.", nameof(remote));
            if (string.IsNullOrWhiteSpace(local)) throw new ArgumentException(nameof(local));
            var path = Path.GetFullPath(local);
            await gate.WaitAsync(token).ConfigureAwait(false);
            try
            {
                if (closed != 0) throw new ObjectDisposedException(GetType().Name);
                if (upload)
                {
                    using (var input = File.OpenRead(path))
                        await SendAsync(input, remote, token).ConfigureAwait(false);
                }
                else
                    await WriteFileAsync(path, (output, ct) => ReceiveAsync(remote, output, ct), token)
                        .ConfigureAwait(false);
            }
            finally { gate.Release(); }
        }

        // Commit only complete downloads. Never create missing parent directories.
        protected static async Task WriteFileAsync(string path, Func<Stream, CancellationToken, Task> write,
            CancellationToken token)
        {
            string temp = Path.Combine(Path.GetDirectoryName(path), Path.GetRandomFileName());
            var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            try
            {
                using (output) await write(output, token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                if (File.Exists(path)) File.Replace(temp, path, null);
                else File.Move(temp, path);
            }
            finally { File.Delete(temp); }
        }

        public void Dispose()
        {
            if (Interlocked.Exchange(ref closed, 1) == 0) Close();
        }
    }
}
