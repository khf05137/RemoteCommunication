using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net.Providers
{
    /// <summary>
    /// 設定に応じて FTP、SCP、モックまたは独自プロバイダーの転送セッションを開く窓口です。
    /// </summary>
    public static partial class RemoteFileTransfer
    {
        /// <summary>
        /// 指定の転送方式でセッションを開きます。使用後は呼び出し側で破棄してください。
        /// </summary>
        /// <param name="settings">転送方式と接続先の設定。</param>
        /// <param name="password">接続先の認証に使用するパスワード。標準のモックでは null を指定できます。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>ファイルを送受信できる転送セッション。</returns>
        /// <remarks>
        /// UseMock が有効な間はそのファクトリを優先します。それ以外では Protocol または Assembly と Type の組を指定します。SCP には Common.Net.SshNet.dll が必要です。
        /// </remarks>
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
