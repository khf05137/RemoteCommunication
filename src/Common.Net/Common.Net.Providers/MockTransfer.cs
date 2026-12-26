using System;
using System.Threading;

namespace Common.Net.Providers
{
    /// <remarks>
    /// UseMock は現在の非同期実行コンテキスト内で転送セッションの生成方法を一時的に変更します。
    /// </remarks>
    public static partial class RemoteFileTransfer
    {
        // await をまたいでも、同じ実行コンテキストでは設定したモックを使う。
        static readonly AsyncLocal<MockScope> currentMock = new AsyncLocal<MockScope>();

        /// <summary>
        /// OpenAsync の呼び出しを指定の転送ファクトリに振り替えます。
        /// </summary>
        /// <param name="factory">転送設定とキャンセルトークンを受け取り、モックを生成する関数。</param>
        /// <returns>破棄時に直前のファクトリを復元するスコープ。</returns>
        /// <remarks>
        /// 戻り値を using で管理してください。入れ子にした場合は内側から順に破棄すると直前の設定に戻ります。
        /// </remarks>
        public static IDisposable UseMock(Func<TransferSettings, CancellationToken, IFileTransfer> factory)
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));
            var scope = new MockScope(factory, currentMock.Value);
            currentMock.Value = scope;
            return scope;
        }

        /// <summary>
        /// 非同期処理をまたいで有効な転送セッションの生成方法と、その直前の設定を保持します。
        /// </summary>
        sealed class MockScope : IDisposable
        {
            readonly MockScope previous;
            readonly Func<TransferSettings, CancellationToken, IFileTransfer> factory;
            volatile bool closed;

            /// <summary>
            /// 新しいファクトリと、終了時に復元する外側のスコープを記録します。
            /// </summary>
            /// <param name="factory">転送設定とキャンセルトークンを受け取り、モックを生成する関数。</param>
            /// <param name="previous">現在のスコープを破棄したときに復元する外側のスコープ。</param>
            internal MockScope(Func<TransferSettings, CancellationToken, IFileTransfer> factory,
                MockScope previous)
            {
                this.factory = factory;
                this.previous = previous;
            }

            /// <summary>
            /// 有効なスコープのファクトリから転送セッションを取得し、破棄済みの場合は実通信を行わず例外を返します。
            /// </summary>
            /// <param name="settings">転送方式と接続先の設定。</param>
            /// <param name="token">処理のキャンセルを通知するトークン。</param>
            /// <returns>ファクトリが生成した模擬転送セッション。</returns>
            internal IFileTransfer Open(TransferSettings settings, CancellationToken token)
            {
                // スコープ終了後も動く子タスクが誤って実機に接続するのを防ぐ。
                if (closed) throw new ObjectDisposedException(nameof(MockScope));
                return factory(settings, token) ??
                    throw new InvalidOperationException("Mock factory returned null.");
            }

            /// <summary>
            /// 現在のスコープを閉じて前の設定を復元します。破棄順が逆の場合は例外になります。
            /// </summary>
            public void Dispose()
            {
                if (closed) return;
                if (currentMock.Value != this)
                    throw new InvalidOperationException("Dispose nested mocks in reverse order.");
                closed = true;
                currentMock.Value = previous;
            }
        }
    }
}
