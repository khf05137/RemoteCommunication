# プラグインの差し替えと機能追加

アプリと独自プラグインは [Common.Net.csproj](../src/Common.Net/Common.Net.csproj) を参照します。共通インターフェースの名前空間は `Common.Net.Providers` です。

| 用途 | 共通型 | 接続を生成する型 | 接続後の操作 |
|---|---|---|---|
| コマンド実行 | [Common.Net.Providers](../src/Common.Net/Common.Net.Providers/ShellContracts.cs) | IRemoteShellProvider | IRemoteShell.ExecuteAsync |
| ファイル転送 | [Common.Net.Providers](../src/Common.Net/Common.Net.Providers/FileTransferContracts.cs) | IFileTransferProvider | IFileTransfer.UploadAsync / DownloadAsync |

## 独自のシェル実装を追加する例

1. .NET Framework 4.8 のクラスライブラリを作成します。以下ではアセンブリ名を `Example.Device` にします。
2. Common.Net.csproj をプロジェクト参照します。以下の例は接続を模擬し、機器の状態を返します。
3. ビルドした Example.Device.dll を EXE 横の Plugins に置きます。Common.Net.dll は EXE 横のものを共用します。
4. 下の XML を設定ファイルにして起動します。標準プラグインの選択に使う Protocol は指定しません。

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using Common.Net.Providers;

namespace Example.Device
{
    public sealed class Provider : IRemoteShellProvider
    {
        public Task<IRemoteShell> OpenAsync(RemoteSettings settings,
            string password, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            return Task.FromResult<IRemoteShell>(new Session());
        }

        private sealed class Session : IRemoteShell
        {
            public Task<CommandResult> ExecuteAsync(string command, int timeoutMs,
                CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (command != "status") throw new NotSupportedException(command);
                return Task.FromResult(new CommandResult(new[] { "ready" }));
            }

            public void Dispose() { }
        }
    }
}
```

```xml
<Remote Assembly="Example.Device.dll" Type="Example.Device.Provider" />
```

アプリから `await shell.ExecuteAsync("status")` を呼ぶと Output の先頭が `ready` になります。標準デモのコマンドは cd、pwd、ls なので、例の動作確認には status を呼ぶアプリを使います。

実機用にする場合は OpenAsync で接続し、Session が接続を保持します。初期化途中の失敗はプロバイダー、接続成功後の破棄は呼び出し側が担当します。独自の XML 要素は settings.Options で受け取れます。ファイル転送を置き換える場合は [MockFileTransferProvider](../src/Common.Net/Common.Net.Providers.Mock/MockFileTransferProvider.cs) が小さな実装例です。

## 外部コンポーネントを使わない構成

`Protocol` で Telnet、FTP、Mock を選ぶと本体内の Provider を使います。SSH、SCP を選ぶと `Plugins/Common.Net.SshNet.dll` からそれぞれ `Common.Net.Providers.SshProvider`、`Common.Net.Providers.ScpProvider` を読み込みます。`Assembly="Common.Net.dll"` は本体内を検索し、ほかの DLL 名は EXE 横の `Plugins` から読み込みます。パス指定や解決失敗時の自動切り替えはできません。

プラグインは同一プロセスで動作します。共通 DLL の互換性と依存バージョンの衝突を確認してください。秘密情報を受け取るため、第三者が書き換えられる場所からは読み込まないでください。配布前に、使用しない DLL やテスト用設定が残っていないことを確認します。

## 別の通信機能を追加する場合

既存の操作で表現できる通信方式ならプロバイダーを追加します。ストリームやデータグラムの送受信など、操作や接続の寿命が異なる場合は機能単位で契約を分けます。

- Common.Net.Providers に機能別の契約とエントリーポイントを追加します。
- 外部 DLL の読み込みには [共通ローダー](../src/Common.Net/Common.Net.Providers/PluginLoader.cs) を利用します。
- samples に起動例と秘密情報を含まない設定、tests に外部機器なしで実行できるテストを追加します。
- ソリューションに登録し、README の機能一覧と外部コンポーネント一覧を更新します。
