using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using System.IO;
using KnowledgeCommunication;

namespace RemoteShell.Mock
{
    public sealed class MockProvider : IRemoteShellProvider
    {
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

        sealed class MockShell : IRemoteShell
        {
            readonly Dictionary<string, MockReply> replies =
                new Dictionary<string, MockReply>(StringComparer.Ordinal);
            volatile bool closed;

            internal MockShell(MockReply[] configured)
            {
                foreach (var reply in configured ?? Array.Empty<MockReply>())
                {
                    if (reply == null || string.IsNullOrEmpty(reply.Command))
                        throw new ArgumentException("Reply requires a command.");
                    replies.Add(reply.Command, reply);
                }
            }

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

            public void Dispose() => closed = true;
        }
    }
}
