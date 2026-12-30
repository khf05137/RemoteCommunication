# Common.Net

リモート機器へのコマンド実行とファイル転送を、XML 設定で通信方式ごと切り替えるライブラリ本体です。.NET Framework 4.8 / C# 7.3 対象で、外部パッケージの参照はありません。Telnet、FTP、Mock 実装と共通 API すべてが `Common.Net.dll` 1 本に含まれます。SSH・SCP は [Common.Net.SshNet](../Common.Net.SshNet/) を `Plugins` フォルダーに配置して追加します。

リポジトリ全体の使い方は [ルートの README](../../README.md) を参照してください。

## ソースの構成

| フォルダー | 名前空間 | 内容 |
|---|---|---|
| [Common.Net.Providers](Common.Net.Providers/) | `Common.Net.Providers` | 窓口 API（RemoteShell、RemoteFileTransfer）、設定、インターフェース、標準 Provider、Mock、プラグインローダー |
| [Common.Net.Telnet](Common.Net.Telnet/) | `Common.Net` | TelnetClient、TelnetPromptSession、TelnetCommandExecutor、Telnet プロトコル処理 |
| [Common.Net.Ftp](Common.Net.Ftp/) | `Common.Net` | FtpClient（FtpWebRequest ベース） |
| [Common.Net.Transfers](Common.Net.Transfers/) | `Common.Net` | FileTransferClient（転送の共通基底クラス） |
| [Common.Net.Providers.Telnet](Common.Net.Providers.Telnet/) | `Common.Net.Providers` | TelnetProvider |
| [Common.Net.Providers.Ftp](Common.Net.Providers.Ftp/) | `Common.Net.Providers` | FtpProvider |
| [Common.Net.Providers.Mock](Common.Net.Providers.Mock/) | `Common.Net.Providers` | MockShellProvider、MockFileTransferProvider |

## 2 通りの使い方

### 1. XML 設定と Provider API（推奨）

通信方式を XML で選び、`RemoteShell` と `RemoteFileTransfer` からセッションを開きます。

```csharp
using Common.Net.Providers;

// async メソッド内
var settings = RemoteSettings.Load("remote.xml");
using (var shell = await RemoteShell.OpenAsync(settings, password))
{
	var result = await shell.ExecuteAsync("pwd");
	foreach (string line in result.Output) Console.WriteLine(line);
}

var transfer = TransferSettings.Load("transfer.xml");
using (var files = await RemoteFileTransfer.OpenAsync(transfer, password))
{
	await files.UploadAsync(@"C:\Work\input.bin", "/data/input.bin");
	await files.DownloadAsync("/data/result.bin", @"C:\Work\result.bin");
}
```

- [RemoteShell](Common.Net.Providers/RemoteShell.cs) は `Protocol="SSH"`、`"Telnet"`、`"Mock"`、または `Assembly` と `Type` の組でプロバイダーを選択します。SSH は `Plugins/Common.Net.SshNet.dll` を読み込みます。
- [RemoteFileTransfer](Common.Net.Providers/RemoteFileTransfer.cs) は `Protocol="FTP"`、`"SCP"`、`"Mock"`、または `Assembly` と `Type` の組で選択します。SCP は同じく `Common.Net.SshNet.dll` が必要です。
- 詳細な設定項目と注意点は [Shell.md](Common.Net.Providers/Shell.md) と [FileTransfer.md](Common.Net.Providers/FileTransfer.md) を参照してください。

### 2. クライアントクラスを直接使う

XML 不要で、`Common.Net` 名前空間のクライアントを直接呼びます。

```csharp
using Common.Net;

// Telnet（固定プロンプト方式）
using (var telnet = new TelnetClient())
{
	await telnet.ConnectAsync(host, 23);
	if (!await telnet.LoginAsync(user, password)) throw new UnauthorizedAccessException();
	var shell = await TelnetPromptSession.OpenAsync(telnet);
	var result = await shell.ExecuteAsync("pwd");
}

// FTP
using (var ftp = await FtpClient.OpenAsync(host, user, password))
{
	await ftp.UploadAsync("sample.bin", "/tmp/sample.bin");
	await ftp.DownloadAsync("/tmp/sample.bin", "copy.bin");
}
```

## 公開 API の一覧

### 窓口と設定（Common.Net.Providers）

| 型 | 説明 |
|---|---|
| [RemoteShell](Common.Net.Providers/RemoteShell.cs) | 設定に応じて Telnet、SSH、Mock、独自プロバイダーのシェルを開く静的クラス。`UseMock` でテスト差し替えも可能 |
| [RemoteFileTransfer](Common.Net.Providers/RemoteFileTransfer.cs) | 設定に応じて FTP、SCP、Mock、独自プロバイダーの転送セッションを開く静的クラス。`UseMock` 付き |
| [IRemoteShell](Common.Net.Providers/ShellContracts.cs) | `ExecuteAsync(command, timeoutMs, token)` で 1 行コマンドを実行するセッション |
| [IRemoteShellProvider](Common.Net.Providers/ShellContracts.cs) | `RemoteSettings` から接続済み `IRemoteShell` を生成するファクトリ |
| [RemoteSettings](Common.Net.Providers/ShellContracts.cs) | XML の `Remote` 要素に対応する接続設定。`Load` で DTD 禁止のまま読み込み |
| [CommandResult](Common.Net.Providers/ShellContracts.cs) | 出力行 `Output` と受信ログ `RawLog` を保持する実行結果 |
| [MockReply](Common.Net.Providers/ShellContracts.cs) | モックシェルでコマンド別に応答を定義する XML 要素 |
| [IFileTransfer](Common.Net.Providers/FileTransferContracts.cs) | `UploadAsync` / `DownloadAsync` を持つ転送セッション |
| [IFileTransferProvider](Common.Net.Providers/FileTransferContracts.cs) | `TransferSettings` から接続済み `IFileTransfer` を生成するファクトリ |
| [TransferSettings](Common.Net.Providers/FileTransferContracts.cs) | XML の `Transfer` 要素に対応する接続設定。`Load`、`ValidateConnection` 付き |

### 標準プロバイダーと Mock

| 型 | Protocol | 実装 |
|---|---|---|
| [TelnetProvider](Common.Net.Providers.Telnet/TelnetProvider.cs) | Telnet | TelnetClient + 固定プロンプトの TelnetPromptSession |
| [FtpProvider](Common.Net.Providers.Ftp/FtpProvider.cs) | FTP | FtpClient（FtpWebRequest、パッシブ・バイナリ） |
| [MockShellProvider](Common.Net.Providers.Mock/MockShellProvider.cs) | Mock | 登録済み応答を完全一致で返す模擬シェル。`DataSource` の外部 XML も指定可 |
| [MockFileTransferProvider](Common.Net.Providers.Mock/MockFileTransferProvider.cs) | Mock | `MockRoot` フォルダーを実際に読み書きして転送を模擬 |

### クライアントクラス（Common.Net）

| 型 | 説明 |
|---|---|
| [TelnetClient](Common.Net.Telnet/TelnetClient.cs) | 1 本の TCP 接続で Telnet のオプション交渉、ログイン、文字列の送受信を行います。`LogReceived` / `CommandSent` イベント付き |
| [TelnetPromptSession](Common.Net.Telnet/TelnetPromptSession.cs) | 固定プロンプト `__READY__> ` の再出現を完了とみなす対話型セッション。`OpenAsync` で PS1 を設定します |
| [TelnetCommandExecutor](Common.Net.Telnet/TelnetCommandExecutor.cs) | 一意な開始・終了マーカーで出力と終了コードを取り出す実行方法。`TelnetCommandResult.ExitCode` / `Success` を提供します |
| [FtpClient](Common.Net.Ftp/FtpClient.cs) | PWD でログインを確認し、STOR / RETR で転送します。既定で制御接続を再利用（`keepAlive`） |
| [FileTransferClient](Common.Net.Transfers/FileTransferClient.cs) | ファイル名の検査、転送の直列化、ダウンロード時の一時ファイル置換を共通化する抽象基底クラス |

### 独自プロバイダー向けの基底クラス

| 型 | 説明 |
|---|---|
| [ShellProviderBase](Common.Net.Providers/ShellProviderBase.cs) | 設定の検査、セッション生成、初期化失敗時の後始末を共通化。内部の `Session` がコマンド実行の直列化とエラー時の切断を担います |
| [FileTransferBase](Common.Net.Providers/FileTransferBase.cs) | FileTransferClient を `IFileTransfer` として使えるようにした抽象基底クラス |
| [FileTransferAdapter](Common.Net.Providers/FileTransferBase.cs) | 所有する FileTransferClient の処理を `IFileTransfer` に委譲します |

## 独自プロバイダーの追加

1. `Common.Net.csproj` を参照するクラスライブラリを作ります。
2. 引数なし public コンストラクターを持つ public クラスに `IRemoteShellProvider` または `IFileTransferProvider` を実装し、接続済みセッションを返します。
3. DLL を EXE 横の `Plugins` フォルダーに配置し、XML の `Assembly` と `Type` を変更します。

[PluginLoader](Common.Net.Providers/PluginLoader.cs) は DLL 名と型名を検査して生成します。パスの指定、リ解析ポイント、抽象型、ジェネリック型、引数なしコンストラクターの欠如は拒否します。詳細は [docs/plugins.md](../../docs/plugins.md) を参照してください。

## テスト用の差し替え（UseMock）

`RemoteShell.UseMock` と `RemoteFileTransfer.UseMock` は現在の非同期実行コンテキスト内（`AsyncLocal`）で OpenAsync をファクトリに振り替えます。await をまたいでも有効で、`using` 終了時に直前の設定へ戻ります。入れ子にした場合は内側から順に破棄してください。

```csharp
var mock = new Mock<IRemoteShell>();
mock.Setup(x => x.ExecuteAsync("pwd", 10000, It.IsAny<CancellationToken>()))
	.ReturnsAsync(new CommandResult(new[] { "/mock" }));

using (RemoteShell.UseMock((settings, token) => mock.Object))
{
	using (var shell = await RemoteShell.OpenAsync(new RemoteSettings { Protocol = "SSH" }, null))
		Assert.AreEqual("/mock", (await shell.ExecuteAsync("pwd")).Output[0]);
}
```

## ビルドと配布

```powershell
dotnet build src/Common.Net/Common.Net.csproj -c Release
```

`src/Common.Net/bin/Release/net48/Common.Net.dll` を EXE と同じ場所に配置します。SSH・SCP も使う場合は [Common.Net.SshNet](../Common.Net.SshNet/) をビルドし、依存 DLL とともに EXE 横の `Plugins` に配置してください。バインドリダイレクトの例は [RemoteShellDemo の App.config](../../samples/RemoteShellDemo/App.config) を参照します。

プラグインはアプリの権限で動作し接続パスワードも受け取るため、信頼できる DLL のみを使い、設定ファイルと Plugins の書き込み権限を管理してください。

## 関連ドキュメント

- [シェルの設定と使い方](Common.Net.Providers/Shell.md)
- [ファイル転送の設定と使い方](Common.Net.Providers/FileTransfer.md)
- [独自プラグインの作り方](../../docs/plugins.md)
- [FTP の KeepAlive 比較](../../docs/ftp-keepalive.md) / [FluentFTP 比較](../../docs/ftp-comparison.md)
- [ルートの README](../../README.md)