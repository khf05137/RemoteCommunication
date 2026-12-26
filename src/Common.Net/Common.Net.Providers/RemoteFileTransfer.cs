using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net.Providers
{
    public static partial class RemoteFileTransfer
    {
        public static async Task<IFileTransfer> OpenAsync(TransferSettings settings, string password,
            CancellationToken cancellationToken = default(CancellationToken))
        {
            if (settings == null) throw new ArgumentNullException(nameof(settings));
            cancellationToken.ThrowIfCancellationRequested();
            var scope = currentMock.Value;
            if (scope != null) return scope.Open(settings, cancellationToken);

            IFileTransferProvider provider;
            if (settings.Assembly == null && settings.Type == null)
            {
                switch (settings.Protocol?.Trim().ToUpperInvariant())
                {
                    case "SCP":
                        provider = PluginLoader.Load<IFileTransferProvider>(
                            "Common.Net.SshNet.dll", "Common.Net.Providers.ScpProvider");
                        break;
                    case "FTP":
                        provider = new FtpProvider();
                        break;
                    case "MOCK":
                        provider = new MockFileTransferProvider();
                        break;
                    default: throw new ArgumentException("Specify Protocol or both Assembly and Type.");
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(settings.Protocol))
                    throw new ArgumentException("Do not combine Protocol with Assembly and Type.");
                provider = PluginLoader.Load<IFileTransferProvider>(settings.Assembly, settings.Type);
            }

            return await provider.OpenAsync(settings, password, cancellationToken).ConfigureAwait(false)
                ?? throw new InvalidOperationException("The provider returned no session.");
        }
    }
}
