using System;
using System.Threading;
using System.Threading.Tasks;

namespace KnowledgeCommunication
{
    public abstract class ShellProviderBase : IRemoteShellProvider
    {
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

        protected abstract Session CreateSession();

        protected abstract class Session : IRemoteShell
        {
            readonly SemaphoreSlim gate = new SemaphoreSlim(1, 1);
            int closed;
            public bool StripEcho { get; internal set; }
            public abstract Task Connect(RemoteSettings settings, string password, CancellationToken token);
            protected abstract Task<CommandResult> Run(string command, int ms, CancellationToken token);
            protected abstract void Close();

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

            public void Dispose()
            {
                if (Interlocked.Exchange(ref closed, 1) == 0) Close();
            }
        }
    }
}
