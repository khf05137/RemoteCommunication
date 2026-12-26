# RemoteFileTransfer — FTP / SCP / Mock

.NET Framework 4.8、C# 7.3。Visual Studio 2022 でルートの RemoteCommunication.sln を開き、RemoteFileTransferDemo をビルドします。コマンド実行用の [RemoteShell](../RemoteShell/) と独立して設定できます。

## 既存ディレクトリへの転送

```csharp
using KnowledgeCommunication;

// async メソッド内
var settings = TransferSettings.Load("transfer.xml");
using (var transfer = await RemoteFileTransfer.OpenAsync(settings, password))
{
    await transfer.UploadAsync(@"C:\Work\input.bin", "/data/input.bin");
    await transfer.DownloadAsync("/data/result.bin", @"C:\Work\result.bin");
}
```

引数はどちらも「転送元、転送先」の順です。両方ともファイル名まで指定します。リモートパスには / を使います。ディレクトリ作成、一覧、再帰転送は含みません。必要なら先に RemoteShell でディレクトリを用意します。シェルの cd は別接続に引き継がれません。FTP のルートはサーバー設定により SSH で見えるルートと異なる場合があります。

- 同じ IFileTransfer で複数回転送できます。インスタンスごとに処理を直列化します。
- 同名ファイルは上書き対象です。ダウンロードは保存先と同じディレクトリに一時保存し、成功後に置換します。アップロードは FTP / SCP で直接書き込むので、中断時にはリモートに不完全なファイルが残る場合があります。
- 各メソッドの最後に CancellationToken を渡せます。TimeoutMs の既定値は 30000 で、接続や通信の待ち時間に適用します。FTP ではログイン確認と各転送にそれぞれ TimeoutMs の上限を適用します。複数の処理を通した期限には CancellationTokenSource.CancelAfter を利用します。SCP は同期 API をワーカースレッドで実行し、中断要求時に接続を閉じます。中断後は接続を作り直してください。

## XML の設定

[FTP](../../samples/RemoteFileTransferDemo/transfer.ftp.xml) と [SCP](../../samples/RemoteFileTransferDemo/transfer.scp.xml) の設定をまとめると、同じホスト・ユーザーなら Protocol の変更だけで切り替えられます。Port を指定すると個別の FtpPort、ScpPort より優先します。

```xml
<Transfer Protocol="SCP">
  <Host>127.0.0.1</Host>
  <User>testuser</User>
  <FtpPort>21</FtpPort>
  <ScpPort>22</ScpPort>
  <HostKeySha256>SHA256:REPLACE_WITH_VERIFIED_HOST_KEY</HostKeySha256>
  <TimeoutMs>30000</TimeoutMs>
</Transfer>
```

- FTP は .NET Framework 4.8 標準の [System.Net.FtpWebRequest](https://learn.microsoft.com/ja-jp/dotnet/api/system.net.ftpwebrequest?view=netframework-4.8) でバイナリ・パッシブ転送します。外部 FTP パッケージは不要です。OpenAsync は PWD でログインを確認し、転送ごとに直接接続します。先頭が / のパスは FTP ルート基準、それ以外はログイン先基準です。平文通信なので隔離された検証環境で使います。
- SCP は [SSH.NET の Renci.SshNet.ScpClient](https://sshnet.github.io/SSH.NET/api/Renci.SshNet.ScpClient.html) を使います。接続先で SCP プロトコルが必要です。SFTP 専用のサーバーは対象外です。HostKeySha256 は管理者など信頼できる経路で確認したサーバーのホスト鍵指紋に置換します。不一致時は接続を拒否します。
- パスワードは OpenAsync の引数です。デモは環境変数 REMOTE_PASSWORD から取得します。Mock では不要です。

[FTP の KeepAlive 比較結果と再実行手順](../../docs/ftp-keepalive.md) / [標準 FTP 改良版と FluentFTP の比較](../../docs/ftp-comparison.md)

## プラグイン指定と配布

旧版から更新する場合は、空の出力先にビルドし、配布先の Plugins に旧 FTP 用の FluentFTP.dll が残っていないことを確認してください。

Protocol の代わりに Assembly と Type の両方を指定できます。併記や解決失敗は例外になります。

| Protocol | Assembly | Type |
|---|---|---|
| FTP | RemoteFileTransfer.Ftp.dll | RemoteFileTransfer.Ftp.FtpProvider |
| SCP | RemoteFileTransfer.Scp.dll | RemoteFileTransfer.Scp.ScpProvider |
| Mock | RemoteFileTransfer.Mock.dll | RemoteFileTransfer.Mock.MockProvider |

```xml
<Transfer Assembly="RemoteFileTransfer.Mock.dll" Type="RemoteFileTransfer.Mock.MockProvider">
  <MockRoot>mock-root</MockRoot>
</Transfer>
```

既存アプリから RemoteFileTransfer.csproj を参照します。EXE 横に RemoteFileTransfer.dll と RemoteFileTransfer.Abstractions.dll、EXE 横の Plugins に必要なプラグインと依存 DLL を配置します。共通の Abstractions DLL は EXE 横のみです。デモとテストでは [Plugins.targets](Plugins.targets) がコピーします。SCP の依存バージョンの調整は [App.config](../../samples/RemoteFileTransferDemo/App.config) を参照してください。RemoteShell と併用する場合は同じバージョンの SSH.NET 一式を共用できます。

独自 DLL は [IFileTransferProvider](../RemoteFileTransfer.Abstractions/Contracts.cs) を実装した引数なしコンストラクター付き public クラスを用意し、接続済みの IFileTransfer を返します。XML の独自要素は Options に入ります。プラグインはアプリ権限で動作しパスワードを受け取るため、信頼できる DLL のみを使い、設定と Plugins の書き込み権限を管理してください。

## Mock で試す

[デモ](../../samples/RemoteFileTransferDemo/) の MockRoot は XML からの相対パス、または絶対パスです。専用の既存フォルダーを使ってください。Mock はその配下でファイルを実際に読み書きし、先頭の / は MockRoot を意味します。次の例ではテスト用フォルダーを PowerShell で事前に用意します。

```powershell
$dir = '.\samples\RemoteFileTransferDemo\bin\Release\net48'
New-Item -ItemType Directory -Force "$dir\mock-root" | Out-Null
& "$dir\RemoteFileTransferDemo.exe" "$dir\transfer.mock.xml" put "$dir\transfer.ftp.xml" /sample.xml
& "$dir\RemoteFileTransferDemo.exe" "$dir\transfer.mock.xml" get /sample.xml "$dir\received.xml"
```

アプリ内部の OpenAsync を MSTest から直接差し替える場合は次のように使います。

```csharp
var mock = new Mock<IFileTransfer>();
using (RemoteFileTransfer.UseMock((s, token) => mock.Object))
{
    // この非同期実行コンテキスト内でテスト対象を呼ぶ
    using (var client = await RemoteFileTransfer.OpenAsync(settings, null))
        await client.UploadAsync("input.bin", "/data/input.bin");
}
mock.Verify(x => x.UploadAsync("input.bin", "/data/input.bin", CancellationToken.None), Times.Once());
```

[テストコード](../../tests/RemoteFileTransfer.Tests/TransferTests.cs) は Visual Studio のテスト エクスプローラー、または Windows でリポジトリ直下から `dotnet test tests/RemoteFileTransfer.Tests/RemoteFileTransfer.Tests.csproj` で実行できます。
