using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using RemoteShellDemo;

namespace RemoteShellTests
{
    [TestClass]
    public class DirectoryListingTests
    {
        [TestMethod]
        public async Task RunsCommandsInOrderAndWritesOutputLines()
        {
            var shell = new Mock<IRemoteShell>(MockBehavior.Strict);
            var sequence = new MockSequence();
            var token = new CancellationTokenSource().Token;
            shell.InSequence(sequence).Setup(x => x.ExecuteAsync("cd /tmp", 10000, token))
                .ReturnsAsync(new CommandResult(Array.Empty<string>()));
            shell.InSequence(sequence).Setup(x => x.ExecuteAsync("pwd", 10000, token))
                .ReturnsAsync(new CommandResult(new[] { "/tmp" }, "raw terminal log"));
            shell.InSequence(sequence).Setup(x => x.ExecuteAsync("ls -la", 10000, token))
                .ReturnsAsync(new CommandResult(new[] { "a.txt", "日本語.txt" }));

            var lines = new List<string>();
            await DirectoryListing.RunAsync(shell.Object, lines.Add, token);

            CollectionAssert.AreEqual(new[] {
                "> cd /tmp", "> pwd", "/tmp", "> ls -la", "a.txt", "日本語.txt"
            }, lines);
            shell.Verify(x => x.Dispose(), Times.Never());
        }

        [TestMethod]
        public async Task TimeoutStopsSubsequentCommands()
        {
            var shell = new Mock<IRemoteShell>(MockBehavior.Strict);
            shell.Setup(x => x.ExecuteAsync("cd /tmp", 10000, CancellationToken.None))
                .ThrowsAsync(new TimeoutException());

            await Assert.ThrowsExceptionAsync<TimeoutException>(
                () => DirectoryListing.RunAsync(shell.Object, _ => { }));

            shell.Verify(x => x.ExecuteAsync("cd /tmp", 10000, CancellationToken.None), Times.Once());
            shell.VerifyNoOtherCalls();
        }

        [TestMethod]
        public async Task CancelledBeforeStartSkipsAllCommands()
        {
            var shell = new Mock<IRemoteShell>(MockBehavior.Strict);
            await Assert.ThrowsExceptionAsync<OperationCanceledException>(
                () => DirectoryListing.RunAsync(shell.Object, _ => { }, new CancellationToken(true)));
            shell.VerifyNoOtherCalls();
        }
    }
}
