# 小さなファイルの連続転送と FTP 接続の寿命

[配布用の FTP プラグイン](../src/Common.Net/Common.Net.Providers/FileTransfer.md) はこの測定後に標準改良版を採用しました。再現用に比較時点の実装を残しています。[比較用プロジェクト](../tests/FtpComparison/) はソリューションから独立しており、通常のビルドでは FluentFTP を復元しません。

## 比較条件

Windows Server 2022、.NET Framework 4.8 向け Release ビルドで、ループバック上の簡易サーバーに 1 KiB のファイルを 100 件、PASV・バイナリで順次送信しました。接続開始から Dispose 完了までを測定し、サーバーでは全件のバイト列を照合しました。各方式を 1 回ずつ予熱した後に実行順をずらして 3 回測定しています。サーバーへのディスク書き込み、実回線の遅延、大容量ファイルは含みません。

| ログ名 | 処理 |
|---|---|
| baseline | [旧版](../tests/FtpBaseline/FtpProvider.cs) をリンク。ログイン確認後、毎回接続 |
| pooled | [標準改良版](../tests/FtpComparison/PooledProvider.cs)。接続ごとに一意の ConnectionGroupName、KeepAlive=true、終了時のみ PWD と KeepAlive=false |
| fluent | [FluentFTP 55.1.0](../tests/FtpComparison/FluentProvider.cs) の AsyncFtpClient.UploadStream。NoCheck、ディレクトリ作成なし |
| openWrite | 同じ FluentFTP で OpenWrite、CopyToAsync、ストリームを閉じた後に GetReply で 226 または 250 を確認 |

FluentFTP 55.1.0 の [UploadFileInternalAsync のソース](https://github.com/robinrodricks/FluentFTP/blob/f051d6425342bc99617d933af3580f718c381f64/FluentFTP/Client/AsyncClient/UploadFileInternal.cs#L266-L283) には、送信後に 100 ms 待つ処理があります。100 件では待ち時間だけで約 10 秒になります。OpenWrite にはこの高水準 API の処理は入りません。両方式ともダウンロードは DownloadStream です。

## 測定結果

[Windows 実行ログ](https://github.com/khf05137/RemoteCommunication/actions/runs/51917418367) / [測定行の抜粋](ftp-comparison-results.txt)

| 方式 | 1 回目 | 2 回目 | 3 回目 | 中央値 | ログイン数 | QUIT 数 |
|---|---:|---:|---:|---:|---:|---:|
| 旧版 | 148 ms | 149 ms | 160 ms | 149 ms | 101 | 101 |
| 標準改良版 | 83 ms | 87 ms | 80 ms | 83 ms | 1 | 1 |
| FluentFTP UploadStream | 11020 ms | 11015 ms | 10982 ms | 11015 ms | 1 | 1 |
| FluentFTP OpenWrite | 195 ms | 201 ms | 191 ms | 195 ms | 1 | 1 |

データ接続は全方式で 100 本です。Dispose 完了の 200 ms 後に残っていた制御接続は全方式で 0 本でした。ローカルでの短い転送に限った結果であり、実機での比率を保証しません。

## 切断・再認証・拒否

下表は各条件を 3 回ずつ測定した結果です。初回の送信成功から 500 ms 後にサーバー側で制御接続を閉じ、同じ IFileTransfer に対する次の 1 回を調べました。FIN は通知なし、421 は FTP の終了通知を送ってから FIN としたケースです。FluentFTP の両方式で同じ成否でした。

| 条件 | 標準改良版 | FluentFTP 55.1.0 |
|---|---|---|
| FIN 後の送信 | 1 回の再試行で成功 | IOException |
| FIN 後の受信 | 独自再試行なしで成功 | IOException |
| 421 後の送信 | 1 回の再試行で成功 | 成功 |
| 421 後の受信 | 独自再試行なしで成功 | 成功 |
| FIN / 421 後に転送せず Dispose | 残存接続なし | 残存接続なし |
| 550 書き込み拒否 | エラー、STOR 1 回 | エラー、STOR 1 回 |

- 同じユーザーで異なるパスワードを指定した 2 セッション、別ユーザー、最初のユーザーで再オープンの計 4 セッションに対し、どの方式も 4 回のログインを確認しました。模擬サーバーは資格情報の送信を識別し、値の正否までは検証しません。2 番目のセッションを閉じた後も最初の接続 ID で送信できました。
- 標準改良版は送信ストリーム取得中に EndGetRequestStream 由来の NullReferenceException を検出した場合だけ、新しいリクエストで 1 回再試行します。今回の復帰試験では 2 ファイルに対し STOR は 2 回でした。一般に、ストリーム取得前でもサーバー側に STOR が届く可能性があります。転送途中の再送や二重書き込みの安全性は保証しません。
- 550 時に標準改良版はログインが計 2 回ありました。送信の再試行ではなく、終了用 PWD による再接続と整合します。FluentFTP は計 1 回でした。標準改良版の Dispose は通信待ちを伴い、終了時の例外を記録して呼び出し側には伝えません。
- FluentFTP に独自の再試行は追加していません。運用時には通知なしの切断への対応が必要です。配布版は標準改良版を基に、再試行と初回のタイムアウトを共通化し、要求失敗後の終了用 PWD を省略しています。

## 再実行

Windows でリポジトリ直下から実行します。実機やパスワードは不要です。

```powershell
dotnet run --project tests/FtpComparison/FtpComparison.csproj -c Release
```

[専用ワークフロー](../.github/workflows/ftp-comparison.yml) からも実行できます。試行 0 は予熱、batch の elapsed はミリ秒です。CMP 行は試行ごとの集計、IDS 行は接続ごとのイベントです。通信エラーは観測結果として記録するため、ジョブの成功だけで全転送の成功とは判定できません。
