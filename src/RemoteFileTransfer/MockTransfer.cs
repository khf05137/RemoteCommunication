using System;
using System.Threading;

namespace KnowledgeCommunication
{
    public static partial class RemoteFileTransfer
    {
        // An override follows the current execution context across await.
        static readonly AsyncLocal<MockScope> currentMock = new AsyncLocal<MockScope>();

        public static IDisposable UseMock(Func<TransferSettings, CancellationToken, IFileTransfer> factory)
        {
            if (factory == null) throw new ArgumentNullException(nameof(factory));
            var scope = new MockScope(factory, currentMock.Value);
            currentMock.Value = scope;
            return scope;
        }

        sealed class MockScope : IDisposable
        {
            readonly MockScope previous;
            readonly Func<TransferSettings, CancellationToken, IFileTransfer> factory;
            volatile bool closed;

            internal MockScope(Func<TransferSettings, CancellationToken, IFileTransfer> factory,
                MockScope previous)
            {
                this.factory = factory;
                this.previous = previous;
            }

            internal IFileTransfer Open(TransferSettings settings, CancellationToken token)
            {
                // A child task that outlives its scope must never fall back to the network.
                if (closed) throw new ObjectDisposedException(nameof(MockScope));
                return factory(settings, token) ??
                    throw new InvalidOperationException("Mock factory returned null.");
            }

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
