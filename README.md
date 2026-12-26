# RemoteCommunication

C# でリモート機器に接続するためのプラグイン式ライブラリです。XML を切り替えると、同じアプリで実機とローカルのモックを使い分けられます。コマンド実行とファイル転送の通信方式は別々に選べます。

| やりたいこと | API | 標準プラグイン | 実行例 |
|---|---|---|---|
| Linux シェルでコマンドを順に実行 | [RemoteShell](src/Common.Net.Providers/Shell.md) | Telnet、SSH、Mock | [コンソールデモ](samples/RemoteShellDemo/) |
| ファイルを 1 件ずつ送受信 | [RemoteFileTransfer](src/Common.Net.Providers/FileTransfer.md) | FTP、SCP、Mock | [put / get](samples/RemoteFileTransferDemo/) |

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

## クライアントを直接使う

通信方式が決まっている場合は、必要なプロジェクトだけを参照して `using Common.Net;` で利用できます。XML、Plugins フォルダー、RemoteShell / RemoteFileTransfer は不要です。

| クラス | 参照するプロジェクト | 依存関係 |
|---|---|---|
| TelnetClient、TelnetPromptSession | [Common.Net.Telnet](src/Common.Net.Telnet/) | .NET Framework のみ |
| SshClient | [Common.Net.Ssh](src/Common.Net.Ssh/) | SSH.NET |
| FtpClient | [Common.Net.Ftp](src/Common.Net.Ftp/) | Common.Net.Transfers |
| ScpClient | [Common.Net.Scp](src/Common.Net.Scp/) | Common.Net.Transfers、SSH.NET |

以下の各ブロックは独立した例です。接続情報は呼び出し側で用意します。SSH と SCP の `hostKeySha256` には信頼できる経路で確認したサーバーのホスト鍵指紋を渡してください。Telnet と FTP は隔離した検証環境向けです。

```csharp
using Common.Net;

// async メソッド内
using (var telnet = new TelnetClient())
{
    await telnet.ConnectAsync(host, 23);
    if (!await telnet.LoginAsync(user, password)) throw new System.UnauthorizedAccessException();
    var shell = await TelnetPromptSession.OpenAsync(telnet);
    var result = await shell.ExecuteAsync("pwd");
    foreach (var line in result.Output) System.Console.WriteLine(line);
}

using (var ssh = await SshClient.OpenAsync(host, user, password, hostKeySha256))
{
    var result = await ssh.ExecuteAsync("pwd");
    foreach (var line in result.Output) System.Console.WriteLine(line);
}

using (var ftp = await FtpClient.OpenAsync(host, user, password))
{
    await ftp.UploadAsync("sample.bin", "/tmp/sample.bin");
    await ftp.DownloadAsync("/tmp/sample.bin", "copy.bin");
}

using (var scp = await ScpClient.OpenAsync(host, user, password, hostKeySha256))
{
    await scp.UploadAsync("sample.bin", "/tmp/sample.bin");
}
```

FTP は既定で接続を再利用します。無効化する場合は `OpenAsync` に `keepAlive: false` を指定します。転送先ディレクトリは事前に作成してください。SSH.NET も直接使う場合は `Common.Net.SshClient` のように完全修飾すると同名の型を区別できます。

旧 Telnet を直接参照していたアプリは参照先を `Common.Net.Telnet.csproj` に切り替え、`using KnowledgeCommunication.Telnet;` を `using Common.Net;` に変更し、再ビルドしてください。Provider を利用するアプリと独自プラグインは `using KnowledgeCommunication;` を `using Common.Net.Providers;` に変更して再ビルドしてください。配布時は [シェル](src/Common.Net.Providers/Shell.md) と [ファイル転送](src/Common.Net.Providers/FileTransfer.md) の依存 DLL も更新してください。

## 設定で通信方式を切り替える

| プロジェクト名・フォルダー名・名前空間 | 主な型 |
|---|---|
| `Common.Net.Providers` | RemoteShell、RemoteFileTransfer、設定、共通インターフェース、基底クラス |
| `Common.Net.Providers.Ssh` | SshProvider |
| `Common.Net.Providers.Telnet` | TelnetProvider |
| `Common.Net.Providers.Ftp` | FtpProvider |
| `Common.Net.Providers.Scp` | ScpProvider |
| `Common.Net.Providers.Mock` | MockShellProvider、MockFileTransferProvider |

`Protocol` 指定は変更不要です。`Assembly` と `Type` を直接指定している場合、標準プラグインの DLL 名と型名を両方更新してください。例えば FTP では `Assembly="Common.Net.Providers.Ftp.dll" Type="Common.Net.Providers.Ftp.FtpProvider"` を指定します。例は [シェル用 XML](samples/RemoteShellDemo/remote.plugin.xml) と [転送用 XML](samples/RemoteFileTransferDemo/transfer.mock.xml) を参照してください。

アプリはシェルと転送に共通の [Common.Net.Providers](src/Common.Net.Providers/Common.Net.Providers.csproj) を参照します。名前空間は `Common.Net.Providers` です。プラグイン DLL は EXE 横の `Plugins` に配置します。

```csharp
using Common.Net.Providers;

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
