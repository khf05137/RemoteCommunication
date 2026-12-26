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

[Common.Net.csproj](src/Common.Net.csproj) を参照し、`using Common.Net;` で各クライアントを直接利用できます。設定ファイルは不要です。

| クラス | ソースフォルダー | 実装 |
|---|---|---|
| TelnetClient、TelnetPromptSession | [Common.Net.Telnet](src/Common.Net.Telnet/) | .NET Framework のみ |
| SshClient | [Common.Net.Ssh](src/Common.Net.Ssh/) | SSH.NET |
| FtpClient | [Common.Net.Ftp](src/Common.Net.Ftp/) | FtpWebRequest |
| ScpClient | [Common.Net.Scp](src/Common.Net.Scp/) | SSH.NET |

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

以前の分割版から移行する場合は、アプリと独自プラグインの参照を `Common.Net.csproj` に切り替えて再ビルドし、新しい出力先に配布してください。

## 設定で通信方式を切り替える

ライブラリは [Common.Net.csproj](src/Common.Net.csproj) の 1 プロジェクトです。ソースフォルダーは通信方式ごとに分かれています。

| 名前空間 | 主な型 |
|---|---|
| `Common.Net` | TelnetClient、SshClient、FtpClient、ScpClient |
| `Common.Net.Providers` | RemoteShell、RemoteFileTransfer、設定とインターフェース、標準 Provider、Mock |

`Protocol` 指定は従来どおりです。`Assembly` と `Type` で標準 Provider を選ぶ場合は、DLL 名を `Common.Net.dll`、型名を `Common.Net.Providers.クラス名` に更新してください。例えば次の指定で FTP を選択します。

```xml
<Transfer Assembly="Common.Net.dll" Type="Common.Net.Providers.FtpProvider">
  <Host>ftp.example.com</Host>
  <User>demo</User>
</Transfer>
```

EXE と同じ場所に `Common.Net.dll` と SSH.NET を含む依存 DLL を配布します。標準 Provider と Mock は内蔵しているため、`Plugins` フォルダーは [独自の外部 DLL](docs/plugins.md) を追加するときだけ使います。設定例は [シェル用 XML](samples/RemoteShellDemo/remote.plugin.xml) と [転送用 XML](samples/RemoteFileTransferDemo/transfer.mock.xml) を参照してください。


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
