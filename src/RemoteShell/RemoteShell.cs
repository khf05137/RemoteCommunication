using System;
using System.Threading;
using System.Threading.Tasks;

namespace KnowledgeCommunication
{
    public static partial class RemoteShell
    {
        public static async Task<IRemoteShell> OpenAsync(RemoteSettings settings, string password,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            cancellationToken.ThrowIfCancellationRequested();
            var scope = currentMock.Value;
            if (scope != null) return scope.Open(settings, cancellationToken);

            var file = settings.Assembly;
            var type = settings.Type;
            if (file == null && type == null)
            {
                string name;
                switch (settings.Protocol?.Trim().ToUpperInvariant())
                {
                    case "SSH": name = "Ssh"; break;
                    case "TELNET": name = "Telnet"; break;
                    case "MOCK": name = "Mock"; break;
                    default: throw new ArgumentException("Specify Protocol or both Assembly and Type.");
                }
                file = "RemoteShell." + name + ".dll";
                type = "RemoteShell." + name + "." + name + "Provider";
            }
            else if (!string.IsNullOrWhiteSpace(settings.Protocol))
                throw new ArgumentException("Do not combine Protocol with Assembly and Type.");

            var provider = PluginLoader.Load<IRemoteShellProvider>(file, type);
            return await provider.OpenAsync(settings, password, cancellationToken).ConfigureAwait(false)
                ?? throw new InvalidOperationException("The provider returned no session.");
        }
    }
}
