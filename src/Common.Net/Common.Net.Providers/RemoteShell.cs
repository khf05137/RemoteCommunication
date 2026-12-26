using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net.Providers
{
    /// <summary>
    /// 設定に応じて Telnet、SSH、モックまたは独自プロバイダーのシェルを開く窓口です。
    /// </summary>
    public static partial class RemoteShell
    {
        /// <summary>
        /// 指定の通信方式でシェルを開きます。使用後は呼び出し側で破棄してください。
        /// </summary>
        /// <param name="settings">シェルの通信方式と接続先の設定。</param>
        /// <param name="password">接続先の認証に使用するパスワード。標準のモックでは null を指定できます。</param>
        /// <param name="cancellationToken">処理のキャンセルを通知するトークン。</param>
        /// <returns>コマンドを実行できるシェルセッション。</returns>
        /// <remarks>
        /// UseMock が有効な間はそのファクトリを優先します。それ以外では Protocol または Assembly と Type の組を指定します。SSH には Common.Net.SshNet.dll が必要です。
        /// </remarks>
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
