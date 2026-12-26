# Telnet / SSH 共通コマンド実行

Visual Studio 2022 でルートの RemoteCommunication.sln を開き、NuGet を復元して [RemoteShellDemo](../../samples/RemoteShellDemo/) をスタートアップに指定します。.NET Framework 4.8 / C# 7.3 が対象です。既存アプリからは Common.Net.Providers.csproj を参照してください。

## 接続プラグインを選ぶ

`RemoteShell.OpenAsync(settings, password)` を使えます。接続先は次のいずれかで選びます。

- `Protocol="SSH"`、`"Telnet"`、`"Mock"` は下表の DLL と型名の短縮指定です。
- `Assembly` と `Type` を両方指定すると、任意の対応プラグインを選べます。Protocol と併記すると例外になります。

| Protocol | Assembly | Type |
|---|---|---|
| SSH | Common.Net.Providers.Ssh.dll | Common.Net.Providers.Ssh.SshProvider |
| Telnet | Common.Net.Providers.Telnet.dll | Common.Net.Providers.Telnet.TelnetProvider |
| Mock | Common.Net.Providers.Mock.dll | Common.Net.Providers.Mock.MockShellProvider |

```xml
<Remote Assembly="Common.Net.Providers.Ssh.dll" Type="Common.Net.Providers.Ssh.SshProvider">
  <Host>127.0.0.1</Host>
  <Port>22</Port>
  <User>testuser</User>
  <HostKeySha256>SHA256:REPLACE_WITH_VERIFIED_HOST_KEY</HostKeySha256>
</Remote>
```

Port を指定すると SshPort / TelnetPort より優先します。認証情報の扱いは下記の実機設定を参照してください。

[デモ用設定](../../samples/RemoteShellDemo/remote.plugin.xml) は次の XML です。DataSource は設定 XML からの相対パスで、[応答ファイル](../../samples/RemoteShellDemo/remote.mock.xml) の Reply 要素を読みます。設定に直接 Reply を書く場合は DataSource を省略します。

```xml
<Remote Assembly="Common.Net.Providers.Mock.dll" Type="Common.Net.Providers.Mock.MockShellProvider">
  <DataSource>remote.mock.xml</DataSource>
</Remote>
```

Release ビルド後、リポジトリ直下から次のコマンドで確認できます。

```powershell
$dir = '.\\samples\\RemoteShellDemo\\bin\\Release\\net48'
& "$dir\\RemoteShellDemo.exe" "$dir\\remote.plugin.xml"
```

## ビルドと配布

デモとテストは [ShellPlugins.targets](ShellPlugins.targets) でシェル用プラグインをビルドし、各出力先の Plugins にコピーします。独自のアプリでは次の配置にします。

1. EXE と同じ場所に Common.Net.Providers.dll と Common.Net.Transfers.dll を配置します。
2. EXE 横の Plugins フォルダーに必要なプロバイダーのビルド出力から DLL をコピーします。Common.Net.Providers.dll と Common.Net.Transfers.dll は EXE 横のものを共用します。Telnet は Common.Net.Telnet.dll、SSH は Common.Net.Ssh.dll、Renci.SshNet.dll とその依存 DLL も必要です。SSH の .NET Framework 向けバインドリダイレクトは [App.config](../../samples/RemoteShellDemo/App.config) を参照してください。
3. 製品で模擬応答を禁止する場合は配布物から Common.Net.Providers.Mock.dll と模擬設定を除きます。古い DLL が残らないよう空の配布先で確認してください。

プラグインはアプリの権限で動作し、接続パスワードも受け取ります。設定と Plugins は管理者など信頼できる人だけが変更できるようにします。Assembly にパスは指定できません。DLL の欠落、型不一致、接続失敗時には例外を返し、別の通信方式には切り替えません。

## 独自プラグインの追加

[Common.Net.Providers](../Common.Net.Providers/ShellContracts.cs) を参照するクラスライブラリを作り、引数なしの public コンストラクターを持つ public クラスに IRemoteShellProvider を実装します。OpenAsync は接続済みの IRemoteShell を返します。接続途中の失敗時はプロバイダーがリソースを解放し、成功後は呼び出し側がセッションを Dispose します。独自の XML 要素は RemoteSettings.Options から取得できます。

例として [MockShellProvider](../Common.Net.Providers.Mock/MockShellProvider.cs) を参照してください。共通インターフェースを維持する限り、追加の DLL と依存 DLL を Plugins に配置し、Assembly と Type を変更してアプリを再起動すれば利用できます。ロード済みの DLL の実行中の置換には対応しません。

## OpenAsync から実通信なしで動かす

アプリの `using (var shell = await RemoteShell.OpenAsync(settings, password))` はそのまま使います。接続先の選択は UseMock の指定、XML のプロバイダー指定の順です。

### アプリを起動して試す場合

[remote.mock.xml](../../samples/RemoteShellDemo/remote.mock.xml) をデモの第1引数に指定します。Release ビルド後、リポジトリ直下から次のように起動できます。

```powershell
$dir = '.\samples\RemoteShellDemo\bin\Release\net48'
& "$dir\RemoteShellDemo.exe" "$dir\remote.mock.xml"
```

```xml
<Remote Protocol="Mock">
  <Reply Command="cd /tmp" />
  <Reply Command="pwd"><Line>/tmp</Line></Reply>
  <Reply Command="ls -la"><Line>report.csv</Line></Reply>
</Remote>
```

Host、User、パスワードは不要です。コマンドを大文字小文字や空白まで含めて完全一致で検索し、毎回同じ行配列を返します。RawLog 要素を省略すると行を LF で連結します。未登録のコマンドは InvalidOperationException になります。実際の cd による状態変化やプロンプト解析は再現しません。実行順で応答を変える場合は Moq の SetupSequence を使えます。

### アプリ内部の OpenAsync を MSTest から差し替える場合

```csharp
var mock = new Mock<IRemoteShell>();
mock.Setup(x => x.ExecuteAsync("pwd", 10000, It.IsAny<CancellationToken>()))
    .ReturnsAsync(new CommandResult(new[] { "/mock" }));

using (RemoteShell.UseMock((settings, token) => mock.Object))
{
    // この範囲で、内部から OpenAsync を呼ぶアプリの処理を実行する
    using (var shell = await RemoteShell.OpenAsync(new RemoteSettings { Protocol = "SSH" }, null))
        Assert.AreEqual("/mock", (await shell.ExecuteAsync("pwd")).Output[0]);
}
```

UseMock は現在の非同期実行コンテキストに適用され、await をまたいでも有効です。using 終了時に以前の設定へ戻ります。別プロセスや実行コンテキストが伝播しない処理には XML を使ってください。OpenAsync ごとにファクトリが呼ばれ、取得したシェルは呼び出し側が破棄します。複数回接続するときは毎回新しいモックを返してください。アプリ自身が OpenAsync より前に行う入力チェックは通常どおり実行されます。

[接続時の例外、並列実行、XML を含むテスト](../../tests/RemoteShell.Tests/RemoteShellOpenTests.cs)

## 実機への接続設定

1. samples/RemoteShellDemo/remote.xml の Host と User を接続先に合わせます。Protocol は SSH または Telnet を指定します。同じホスト、同じユーザーならポートは自動で選ばれます。SSH の例は22、Telnet はWSL2 の設定例として 2323です。通常の Telnet は23に変更してください。
2. SSH の場合は信頼できる管理経路でサーバーのホスト公開鍵の指紋を確認します。Linux 本体での例は `ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub -E sha256` です。実際に SSH.NET と合意する鍵種別の SHA256:... 部分を HostKeySha256 に記入します。鍵が違うときは接続を中止します。Telnet ではこの項目を使いません。Telnet の LoginPrompt はログイン直後の末尾文字です。必要なら $ を # に変更します。
3. デモは環境変数 REMOTE_PASSWORD を読みます。PowerShell なら次の例で一時的に設定できます。業務アプリでは画面入力や資格情報ストアから直接 OpenAsync に渡せます。

```powershell
$env:REMOTE_PASSWORD = (Get-Credential -UserName testuser -Message 'Remote login').GetNetworkCredential().Password
try { & .\samples\RemoteShellDemo\bin\Release\net48\RemoteShellDemo.exe } finally { Remove-Item Env:REMOTE_PASSWORD }
```

実行ファイル横の remote.xml が既定です。別の XML を第1引数で渡せます。設定変更は次回の Load と OpenAsync で反映されます。Telnet は認証情報も平文で流れるため隔離した検証環境に限定してください。

## 呼び出し例（C#）

```csharp
using Common.Net.Providers;

// async メソッド内
var settings = RemoteSettings.Load(path);
using (var shell = await RemoteShell.OpenAsync(settings, password, token))
{
    await shell.ExecuteAsync("cd /tmp", cancellationToken: token);
    var result = await shell.ExecuteAsync("pwd", 10000, token);
    foreach (var line in result.Output) listBox1.Items.Add(line);
}
```

- 1 接続につき 1 シェルです。処理を順に await すると cd や export が次の実行に引き継がれます。同じ接続への呼び出しは直列化します。待ち行列の時間はコマンドのタイムアウトに含みません。
- Output はコマンド終了後の行配列です。端末上の標準出力と標準エラーを含みます。RawLog は受信したテキストで、エコーや末尾のプロンプトも含みます。機密情報の記録に注意してください。エコーしない端末では StripEcho を false にしてください。
- 対象は UTF-8、PS1 を変更できる対話型 Linux シェル、パスワード認証です。単一行で完結する信頼済みのコマンドを渡します。固定プロンプト __READY__> の再出現を完了とみなすため、終了コードや成功は判定しません。プロンプト変更、同じ文字列の出力、制御シーケンス、バックグラウンド出力、追加入力を伴う操作には向きません。応答上限は 4,194,304 文字です。
- 実行中のタイムアウト、キャンセル、切断後は接続を破棄し再接続します。リモート処理の停止は保証されないので、更新系コマンドの再実行前は状態を確認してください。
- [Telnet プラグイン](../Common.Net.Providers.Telnet/) が [Common.Net.Telnet](../Common.Net.Telnet/) を参照します。[SSH プラグイン](../Common.Net.Providers.Ssh/) は [Common.Net.Ssh](../Common.Net.Ssh/) の SshClient を利用します。

[Telnet 実装の解説](https://khf05137.github.io/tech-notes/articles/telnet-client/) / [SSH.NET](https://www.nuget.org/packages/SSH.NET/2026.0.1) / [ShellStream](https://sshnet.github.io/SSH.NET/api/Renci.SshNet.ShellStream.html)

## MSTest と Moq で接続を差し替える

アプリの起動側で接続し、処理には IRemoteShell を渡します。デモでは [Program.cs](../../samples/RemoteShellDemo/Program.cs) が接続と破棄を担当し、[DirectoryListing](../../samples/RemoteShellDemo/DirectoryListing.cs) がコマンドを実行します。単体テストは後者を直接呼ぶので、XML、パスワード、サーバーは不要です。Moq はテストプロジェクトだけで使用します。

扱う処理が pwd のみなら、次のように応答を指定できます。

```csharp
var mock = new Mock<IRemoteShell>(MockBehavior.Strict);
mock.Setup(x => x.ExecuteAsync("pwd", 10000, It.IsAny<CancellationToken>()))
    .ReturnsAsync(new CommandResult(new[] { "/tmp" }));

IRemoteShell shell = mock.Object;
var result = await shell.ExecuteAsync("pwd");
Assert.AreEqual("/tmp", result.Output[0]);
```

Moq の Setup と Verify では省略可能な引数も明記します。RawLog が必要なら CommandResult の第2引数に受信テキストを渡してください。

[テスト一式](../../tests/RemoteShell.Tests/DirectoryListingTests.cs) は Visual Studio のテスト エクスプローラー、または Windows でリポジトリ直下から次のコマンドで実行できます。

```powershell
dotnet test tests/RemoteShell.Tests/RemoteShell.Tests.csproj
```
