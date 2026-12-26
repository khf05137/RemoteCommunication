# プラグインの差し替えと機能追加

アプリは必要な機能のローダーと共通型を参照します。独自プラグインは対応する Abstractions だけを参照し、実際の通信に使うライブラリを選べます。

| 用途 | 共通型 | 接続を生成する型 | 接続後の操作 |
|---|---|---|---|
| コマンド実行 | [RemoteShell.Abstractions](../src/RemoteShell.Abstractions/Contracts.cs) | IRemoteShellProvider | IRemoteShell.ExecuteAsync |
| ファイル転送 | [RemoteFileTransfer.Abstractions](../src/RemoteFileTransfer.Abstractions/Contracts.cs) | IFileTransferProvider | IFileTransfer.UploadAsync / DownloadAsync |

## 独自のシェル実装を追加する例

1. .NET Framework 4.8 のクラスライブラリを作成します。以下ではアセンブリ名を `Example.Device` にします。
2. RemoteShell.Abstractions.csproj をプロジェクト参照します。以下の例は接続を模擬し、機器の状態を返します。
3. ビルドした Example.Device.dll を実行ファイル横の Plugins に置きます。RemoteShell.Abstractions.dll は EXE 横に 1 個だけ置きます。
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

実機用にする場合は OpenAsync で接続し、Session が接続を保持します。初期化途中の失敗はプロバイダー、接続成功後の破棄は呼び出し側が担当します。独自の XML 要素は settings.Options で受け取れます。ファイル転送を置き換える場合は [MockFileTransferProvider](../src/RemoteFileTransfer.Mock/MockProvider.cs) が小さな実装例です。

## 外部コンポーネントを使わない構成

アプリから必要なローダーの csproj を参照します。標準のデモとテストは全プロバイダーをビルドするため、独自の配布構成では必要なプロジェクトだけを選びます。たとえば SSH.NET を使わない場合は RemoteShell.Ssh と RemoteFileTransfer.Scp をビルド・配布対象から外し、代わりのプロバイダーを指定できます。自作アプリにデモの Plugins.targets を取り込む必要はありません。

プラグインは同一プロセスで動作します。共通 DLL の互換性と依存バージョンの衝突を確認してください。秘密情報を受け取るため、第三者が書き換えられる場所からは読み込まないでください。配布前に、使用しない DLL やテスト用設定が残っていないことを確認します。

## 別の通信機能を追加する場合

既存の操作で表現できる通信方式ならプロバイダーを追加します。ストリームやデータグラムの送受信など、操作や接続の寿命が異なる場合は機能単位で契約を分けます。

- src に機能名のプロジェクトと対応する .Abstractions、方式別のプロジェクトを追加します。
- [共通ローダー](../src/Shared/PluginLoader.cs) は各機能の csproj からリンクして利用できます。追加の共通 DLL は不要です。
- samples に起動例と秘密情報を含まない設定、tests に外部機器なしで実行できるテストを追加します。
- ソリューションに登録し、README の機能一覧と外部コンポーネント一覧を更新します。
