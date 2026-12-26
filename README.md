# RemoteCommunication

C# でリモート機器に接続するためのプラグイン式ライブラリです。XML を切り替えると、同じアプリで実機とローカルのモックを使い分けられます。コマンド実行とファイル転送の通信方式は別々に選べます。

| やりたいこと | API | 標準プラグイン | 実行例 |
|---|---|---|---|
| Linux シェルでコマンドを順に実行 | [RemoteShell](src/RemoteShell/) | Telnet、SSH、Mock | [コンソールデモ](samples/RemoteShellDemo/) |
| ファイルを 1 件ずつ送受信 | [RemoteFileTransfer](src/RemoteFileTransfer/) | FTP、SCP、Mock | [put / get](samples/RemoteFileTransferDemo/) |

## まず実機なしで試す

Windows、Visual Studio 2022、.NET Framework 4.8 Developer Pack を想定しています。C# 7.3 対応です。[RemoteCommunication.sln](RemoteCommunication.sln) を開いて NuGet パッケージを復元し、Release でビルドします。以下はリポジトリ直下で実行する PowerShell の例です。最初のビルドには NuGet へのアクセス、または復元済みのパッケージが必要です。

```powershell
dotnet build RemoteCommunication.sln -c Release
$demo = '.\samples\RemoteShellDemo\bin\Release\net48'
& "$demo\RemoteShellDemo.exe" "$demo\remote.plugin.xml"
```

[remote.plugin.xml](samples/RemoteShellDemo/remote.plugin.xml) は Mock を選択します。接続先やパスワードは不要です。出力例は次のとおりです。

```text
> cd /tmp
> pwd
/tmp
> ls -la
report.csv
日本語.txt
```

ファイル転送の Mock は指定したフォルダーを転送先として実際に読み書きします。以下の例は一時フォルダーを用意し、往復後に内容を照合します。

```powershell
$demo = '.\samples\RemoteFileTransferDemo\bin\Release\net48'
$work = Join-Path $env:TEMP ([guid]::NewGuid().ToString())
New-Item -ItemType Directory -Path "$work\mock-root" -Force | Out-Null
Copy-Item "$demo\transfer.mock.xml" "$work\config.xml"
& "$demo\RemoteFileTransferDemo.exe" "$work\config.xml" put "$work\config.xml" /sample.xml
& "$demo\RemoteFileTransferDemo.exe" "$work\config.xml" get /sample.xml "$work\copy.xml"
(Get-FileHash "$work\config.xml").Hash -eq (Get-FileHash "$work\copy.xml").Hash
```

## アプリから使う

既存アプリは必要な機能のプロジェクトを参照します。名前空間は `KnowledgeCommunication` です。プラグイン DLL は EXE 横の `Plugins` に配置します。

```csharp
using KnowledgeCommunication;

// async メソッド内。password は呼び出し元で取得する
var shellSettings = RemoteSettings.Load("remote.xml");
using (var shell = await RemoteShell.OpenAsync(shellSettings, password))
{
    var result = await shell.ExecuteAsync("pwd");
    foreach (string line in result.Output) Console.WriteLine(line);
}

var transferSettings = TransferSettings.Load("transfer.xml");
using (var files = await RemoteFileTransfer.OpenAsync(transferSettings, password))
{
    await files.UploadAsync(@"C:\Work\input.bin", "/data/input.bin");
}
```

- ファイル転送は既存ディレクトリを対象にします。作成が必要ならシェル側で行います。シェルと転送の作業ディレクトリは独立しています。
- SSH と SCP はサーバーのホスト鍵指紋を確認して設定します。Telnet と FTP は平文通信のため、隔離した検証環境に限定してください。
- 実行するコードを選択できる設定ファイルと Plugins は、信頼できる管理者のみが変更できる場所に置いてください。

## 通信ライブラリ

| 通信方式 | 標準プラグインの実装 |
|---|---|
| Telnet | 同梱の TelnetClient |
| SSH / SCP | SSH.NET（Renci.SshNet.SshClient / ScpClient） |
| FTP | .NET Framework 4.8 標準の System.Net.FtpWebRequest（パッシブ・バイナリ） |

## プラグインとテスト

[独自プラグインの作り方](docs/plugins.md) では、別のライブラリを使った実装への差し替えと、新しい通信機能を追加する場合の構成を説明しています。

[シェルのテスト](tests/RemoteShell.Tests/) と [転送のテスト](tests/RemoteFileTransfer.Tests/) は実機を使いません。Visual Studio のテスト エクスプローラーまたは以下のコマンドで実行できます。

```powershell
dotnet test RemoteCommunication.sln -c Release
```

## ライセンス

このリポジトリの独自コードとドキュメントは [MIT-0](LICENSE) です。商用利用、改変、再配布が可能で、独自部分に著作権表示の保持を求めません。第三者のコードやパッケージにはそれぞれの条件が適用されます。配布時は [外部コンポーネント一覧](THIRD-PARTY-NOTICES.md) を確認してください。
