using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net.Providers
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

            IRemoteShellProvider provider;
            if (settings.Assembly == null && settings.Type == null)
            {
                switch (settings.Protocol?.Trim().ToUpperInvariant())
                {
                    case "SSH":
                        provider = PluginLoader.Load<IRemoteShellProvider>(
                            "Common.Net.SshNet.dll", "Common.Net.Providers.SshProvider");
                        break;
                    case "TELNET":
                        provider = new TelnetProvider();
                        break;
                    case "MOCK":
                        provider = new MockShellProvider();
                        break;
                    default: throw new ArgumentException("Specify Protocol or both Assembly and Type.");
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(settings.Protocol))
                    throw new ArgumentException("Do not combine Protocol with Assembly and Type.");
                provider = PluginLoader.Load<IRemoteShellProvider>(settings.Assembly, settings.Type);
            }

            return await provider.OpenAsync(settings, password, cancellationToken).ConfigureAwait(false)
                ?? throw new InvalidOperationException("The provider returned no session.");
        }
    }
}
