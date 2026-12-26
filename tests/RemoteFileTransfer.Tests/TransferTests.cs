using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Common.Net.Providers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace TransferTests
{
    [TestClass]
    public class FileTests
    {
        string dir, local, root;
        TransferSettings settings;

        [TestInitialize]
        public void Init()
        {
            dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            root = Directory.CreateDirectory(Path.Combine(dir, "mock-root")).FullName;
            local = Path.Combine(dir, "local.bin");
            File.WriteAllText(local, "old");
            settings = new TransferSettings { Protocol = "Mock", MockRoot = root };
        }

        [TestCleanup]
        public void Cleanup() => Directory.Delete(dir, true);

        [TestMethod]
        public async Task PluginRequiresVerifiedHostKeyBeforeConnecting()
        {
            var options = new TransferSettings { Protocol = "SCP", Host = "127.0.0.1", User = "demo" };
            var error = await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
                RemoteFileTransfer.OpenAsync(options, "example"));
            StringAssert.Contains(error.Message, "HostKeySha256");
        }

        [DataTestMethod]
        [DataRow(0)]
        [DataRow(65537)]
        public async Task ExplicitPluginRoundTrip(int size)
        {
            var xml = Path.Combine(dir, "transfer.mock.xml");
            File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "transfer.mock.xml"), xml);
            var data = new byte[size];
            new Random(42).NextBytes(data);
            File.WriteAllBytes(local, data);
            using (var client = await RemoteFileTransfer.OpenAsync(TransferSettings.Load(xml), null))
            {
                await client.UploadAsync(local, "/日本語 test.bin");
                File.WriteAllText(local, "replace me");
                await client.DownloadAsync("/日本語 test.bin", local);
            }
            CollectionAssert.AreEqual(data, File.ReadAllBytes(local));
        }

        [DataTestMethod]
        [DataRow("Ftp")]
        [DataRow("Scp")]
        public async Task ResolvesProviderBeforeConnection(string protocol)
        {
            // Lack of a host must reach the provider's validation without opening a socket.
            var options = new TransferSettings { Protocol = protocol };
            var error = await Assert.ThrowsExceptionAsync<ArgumentException>(
                () => RemoteFileTransfer.OpenAsync(options, "example"));
            StringAssert.Contains(error.Message, "Host");

            options.Protocol = null;
            options.Assembly = protocol == "Scp" ? "Common.Net.SshNet.dll" : "Common.Net.dll";
            options.Type = "Common.Net.Providers." + protocol + "Provider";
            var explicitError = await Assert.ThrowsExceptionAsync<ArgumentException>(
                () => RemoteFileTransfer.OpenAsync(options, "example"));
            Assert.AreEqual(error.Message, explicitError.Message);
        }

        [TestMethod]
        public async Task MissingDirectoryIsNotCreated()
        {
            using (var client = await RemoteFileTransfer.OpenAsync(settings, null))
                await Assert.ThrowsExceptionAsync<DirectoryNotFoundException>(
                    () => client.UploadAsync(local, "/missing/file"));
            Assert.IsFalse(Directory.Exists(Path.Combine(root, "missing")));
        }

        [TestMethod]
        public async Task MissingRemotePreservesExistingFile()
        {
            using (var client = await RemoteFileTransfer.OpenAsync(settings, null))
                await Assert.ThrowsExceptionAsync<FileNotFoundException>(
                    () => client.DownloadAsync("/missing.bin", local));
            Assert.AreEqual("old", File.ReadAllText(local));
            Assert.AreEqual(1, Directory.GetFiles(dir).Length);
        }

        [TestMethod]
        public async Task RejectsTraversal()
        {
            using (var client = await RemoteFileTransfer.OpenAsync(settings, null))
                await Assert.ThrowsExceptionAsync<ArgumentException>(() => client.UploadAsync(local, "../out"));
        }

        [TestMethod]
        public async Task CancelledOpenDoesNotCallProvider()
        {
            await Assert.ThrowsExceptionAsync<OperationCanceledException>(() =>
                RemoteFileTransfer.OpenAsync(settings, null, new CancellationToken(true)));
        }

        [TestMethod]
        public async Task OverridesRealConnectionOnlyWithinScope()
        {
            var mock = new Mock<IFileTransfer>();
            settings.Protocol = "SCP";
            using (RemoteFileTransfer.UseMock((s, token) => mock.Object))
            using (var client = await RemoteFileTransfer.OpenAsync(settings, null))
                await client.UploadAsync(local, "/data/file");
            mock.Verify(c => c.UploadAsync(local, "/data/file", CancellationToken.None), Times.Once());
            mock.Verify(c => c.Dispose(), Times.Once());
            settings.Protocol = "Mock";
            using (var client = await RemoteFileTransfer.OpenAsync(settings, null))
                Assert.AreNotSame(mock.Object, client);
        }

        [TestMethod]
        public async Task InvalidAssemblyNeverFallsBack()
        {
            settings.Protocol = null;
            settings.Assembly = "../Common.Net.dll";
            settings.Type = "Common.Net.Providers.MockFileTransferProvider";
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => RemoteFileTransfer.OpenAsync(settings, null));
        }
    }
}
