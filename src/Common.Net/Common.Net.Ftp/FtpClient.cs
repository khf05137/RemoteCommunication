using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Net
{
    /// <summary>
    /// パッシブモードでバイナリ転送を行い、接続の再利用範囲をクライアントごとに分離します。
    /// </summary>
    public sealed class FtpClient : FileTransferClient
    {
        /// <summary>
        /// PWD でログインを確認してから FTP クライアントを返します。
        /// </summary>
        /// <param name="host">接続先のホスト名または IP アドレス。</param>
        /// <param name="user">認証に使用するユーザー名。</param>
        /// <param name="password">認証に使用するパスワード。</param>
        /// <param name="port">接続先の TCP ポート番号。</param>
        /// <param name="timeoutMs">FTP 要求ごとの制限時間（ミリ秒）。</param>
        /// <param name="keepAlive">同じクライアント内で FTP 制御接続の再利用を許可するときは true。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>ログインを確認した FTP クライアント。</returns>
        /// <remarks>
        /// keepAlive が有効な場合、同じクライアントの要求間で制御接続を再利用します。転送の完了を待ってから Dispose を呼び出してください。
        /// </remarks>
        public static async Task<FtpClient> OpenAsync(string host, string user, string password,
            int port = 21, int timeoutMs = 30000, bool keepAlive = true,
            CancellationToken token = default)
        {
            ValidateConnection(host, user, password, port, timeoutMs);
            token.ThrowIfCancellationRequested();
            var session = new FtpClient(host, port, new NetworkCredential(user, password), timeoutMs, keepAlive);
            try
            {
                await session.CheckLoginAsync(token).ConfigureAwait(false);
                return session;
            }
            catch { session.Dispose(); throw; }
        }

        readonly string root;
        readonly bool keepAlive;
        readonly string group = Guid.NewGuid().ToString("N");
        volatile bool idle;
        readonly NetworkCredential credentials;
        readonly int timeout;
        readonly CancellationTokenSource lifetime = new CancellationTokenSource();

        /// <summary>
        /// 接続先の基準 URI、認証情報、要求ごとの制限時間と接続の再利用設定を保持します。
        /// </summary>
        /// <param name="host">接続先のホスト名または IP アドレス。</param>
        /// <param name="port">接続先の TCP ポート番号。</param>
        /// <param name="credentials">FTP サーバーに提示する認証情報。</param>
        /// <param name="timeout">FTP 要求ごとの制限時間（ミリ秒）。</param>
        /// <param name="keepAlive">同じクライアント内で FTP 制御接続の再利用を許可するときは true。</param>
        FtpClient(string host, int port, NetworkCredential credentials, int timeout, bool keepAlive)
        {
            if (Uri.CheckHostName(host) == UriHostNameType.Unknown)
                throw new ArgumentException("Expected a host name or IP address.", nameof(host));
            root = new UriBuilder(Uri.UriSchemeFtp, host, port).Uri.AbsoluteUri;
            this.credentials = credentials;
            this.timeout = timeout;
            this.keepAlive = keepAlive;
        }

        /// <summary>
        /// 作業ディレクトリを問い合わせて、ファイルを変更せずにログインを確認します。
        /// </summary>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>サーバーから PWD の応答を受け取ると完了するタスク。</returns>
        Task CheckLoginAsync(CancellationToken token)
            => RequestAsync(WebRequestMethods.Ftp.PrintWorkingDirectory, "", null, token);

        /// <summary>
        /// STOR で入力ストリームを指定のリモートファイルに送信します。
        /// </summary>
        /// <param name="source">送信するデータを読み取るストリーム。</param>
        /// <param name="path">ファイル名を含むリモートパス。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>データ送信の完了を表すタスク。</returns>
        protected override Task SendAsync(Stream source, string path, CancellationToken token)
            => RequestAsync(WebRequestMethods.Ftp.UploadFile, path, source, token);

        /// <summary>
        /// RETR で取得したファイルを出力ストリームに書き込みます。
        /// </summary>
        /// <param name="path">ファイル名を含むリモートパス。</param>
        /// <param name="destination">受信したデータを書き込むストリーム。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>受信データをストリームに書き終えると完了するタスク。</returns>
        protected override Task ReceiveAsync(string path, Stream destination, CancellationToken token)
            => RequestAsync(WebRequestMethods.Ftp.DownloadFile, path, destination, token);

        /// <summary>
        /// リモートパスを URI に変換し、要求全体にタイムアウトとキャンセルを適用します。
        /// </summary>
        /// <param name="method">PWD、STOR、RETR のいずれかの FTP コマンド。</param>
        /// <param name="path">転送対象のリモートパス。PWD の場合は空文字列。</param>
        /// <param name="data">送信元または受信先のストリーム。PWD の場合は null。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>FTP 要求の完了を表すタスク。</returns>
        async Task RequestAsync(string method, string path, Stream data, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            // FTP の URI では /name はログイン先からの相対パス、/%2Fname は絶対パスを表す。
            var uri = new Uri(root + Uri.EscapeDataString(path));
            idle = false;
            using (var limit = CancellationTokenSource.CreateLinkedTokenSource(token, lifetime.Token))
            {
                limit.CancelAfter(timeout);
                try
                {
                    await ExecuteAsync(uri, method, data, keepAlive, timeout, limit.Token).ConfigureAwait(false);
                    idle = keepAlive;
                }
                catch (Exception ex)
                {
                    token.ThrowIfCancellationRequested();
                    if (lifetime.IsCancellationRequested)
                        throw new ObjectDisposedException(nameof(FtpClient));
                    if (limit.IsCancellationRequested || (ex as WebException)?.Status == WebExceptionStatus.Timeout)
                        throw new TimeoutException("FTP request timed out.", ex);
                    throw;
                }
            }
        }

        /// <summary>
        /// FTP 要求を実行し、転送完了の応答を確認します。
        /// </summary>
        /// <param name="uri">FTP 要求の送信先 URI。</param>
        /// <param name="method">PWD、STOR、RETR のいずれかの FTP コマンド。</param>
        /// <param name="data">送信元または受信先のストリーム。PWD の場合は null。</param>
        /// <param name="reuse">要求完了後も制御接続の再利用を許可するときは true。</param>
        /// <param name="timeoutMs">FTP 要求ごとの制限時間（ミリ秒）。</param>
        /// <param name="token">処理のキャンセルを通知するトークン。</param>
        /// <returns>FTP 要求の完了を表すタスク。</returns>
        /// <remarks>
        /// 接続の再利用が有効で、送信ストリームの取得時に既知の例外が発生した場合に限り、データを書き込む前に 1 回だけ再試行します。
        /// </remarks>
        async Task ExecuteAsync(Uri uri, string method, Stream data, bool reuse, int timeoutMs,
            CancellationToken token)
        {
            for (int attempt = 0; ; attempt++)
            {
                token.ThrowIfCancellationRequested();
                var request = (FtpWebRequest)WebRequest.Create(uri);
                request.Method = method;
                request.Credentials = credentials;
                request.Proxy = null;
                request.UsePassive = true;
                request.UseBinary = true;
                request.ConnectionGroupName = group;
                request.KeepAlive = reuse;
                request.Timeout = request.ReadWriteTimeout = timeoutMs;

                using (token.Register(request.Abort))
                {
                    try
                    {
                        if (method == WebRequestMethods.Ftp.UploadFile)
                        {
                            Stream output;
                            try
                            {
                                output = await request.GetRequestStreamAsync().ConfigureAwait(false);
                            }
                            catch (NullReferenceException ex) when (attempt == 0 && reuse &&
                                ex.StackTrace?.Contains("System.Net.FtpWebRequest.EndGetRequestStream(") == true)
                            {
                                // .NET Framework ではアイドル切断後、送信ストリームの取得時にこの例外が発生することがある。
                                // データを書き込んだ後の再送は避けるため、再試行の対象をストリーム取得に限定する。
                                request.Abort();
                                continue;
                            }
                            using (output)
                                await data.CopyToAsync(output, 81920, token).ConfigureAwait(false);
                        }

                        using (var response = await request.GetResponseAsync().ConfigureAwait(false))
                        {
                            if (method == WebRequestMethods.Ftp.DownloadFile)
                            {
                                using (var input = response.GetResponseStream())
                                    await input.CopyToAsync(data, 81920, token).ConfigureAwait(false);
                            }
                        }
                        token.ThrowIfCancellationRequested();
                        return;
                    }
                    catch (WebException ex)
                    {
                        ex.Response?.Dispose();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// 進行中の要求を中断し、再利用可能な待機中の制御接続があれば短い制限時間で切断を試みます。
        /// </summary>
        protected override void Close()
        {
            lifetime.Cancel();
            // 直前の要求が成功し、制御接続を再利用できる場合だけ終了処理を行う。
            // 要求の失敗後に QUIT のためだけに再ログインするのを避ける。
            if (!idle) return;
            int closeTimeout = Math.Min(timeout, 2000);
            using (var limit = new CancellationTokenSource(closeTimeout))
            {
                try
                {
                    ExecuteAsync(new Uri(root), WebRequestMethods.Ftp.PrintWorkingDirectory,
                        null, false, closeTimeout, limit.Token).GetAwaiter().GetResult();
                }
                catch (Exception ex) when (ex is WebException || ex is IOException ||
                    ex is OperationCanceledException || ex is ObjectDisposedException)
                {
                    // サーバーが先に切断した場合もあるため、終了処理の失敗はログに残す。
                    System.Diagnostics.Trace.TraceWarning("FTP close failed: {0}", ex.GetType().Name);
                }
            }
        }
    }
}
