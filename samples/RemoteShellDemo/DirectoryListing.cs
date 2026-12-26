using System;
using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;

namespace RemoteShellDemo
{
    public static class DirectoryListing
    {
        // The caller owns the session, including disposal.
        public static async Task RunAsync(IRemoteShell shell, Action<string> writeLine,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (shell == null) throw new ArgumentNullException(nameof(shell));
            if (writeLine == null) throw new ArgumentNullException(nameof(writeLine));

            foreach (var command in new[] { "cd /tmp", "pwd", "ls -la" })
            {
                cancellationToken.ThrowIfCancellationRequested();
                writeLine("> " + command);
                var result = await shell.ExecuteAsync(command, cancellationToken: cancellationToken);
                foreach (var line in result.Output) writeLine(line);
            }
        }
    }
}
