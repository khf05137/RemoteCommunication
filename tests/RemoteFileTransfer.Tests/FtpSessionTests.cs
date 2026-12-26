using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using KnowledgeCommunication;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Server = global::Program.LoopbackServer;

namespace TransferTests
{
    [TestClass]
    public class FtpSessionTests
    {
        readonly byte[] payload = new byte[1024];
        Server server;
        string file;
        TransferSettings settings;

        [TestInitialize]
        public void Start()
        {
            new Random(42).NextBytes(payload);
            file = Path.GetTempFileName();
            File.WriteAllBytes(file, payload);
            server = new Server(payload);
            settings = new TransferSettings
            {
                Protocol = "FTP", Host = "127.0.0.1", Port = server.Port,
                User = "demo", TimeoutMs = 5000
            };
        }

        [TestCleanup]
        public void Stop()
        {
            server.Dispose();
            File.Delete(file);
        }

        async Task WaitForClose(int count)
        {
            for (int i = 0; i < 100 && server.Active != count; i++)
                await Task.Delay(20);
            Assert.AreEqual(count, server.Active);
        }

        [TestMethod, Timeout(30000)]
        public async Task ReusesOneControlConnectionAndQuitsOnDispose()
        {
            using (var ftp = await RemoteFileTransfer.OpenAsync(settings, "example"))
            {
                for (int i = 0; i < 100; i++)
                    await ftp.UploadAsync(file, "/data/" + i + ".bin");
                File.WriteAllText(file, "old");
                await ftp.DownloadAsync("/data/99.bin", file);
                CollectionAssert.AreEqual(payload, File.ReadAllBytes(file));
                Assert.AreEqual(1, server.Active);
            }
            await WaitForClose(0);
            Assert.AreEqual(100, server.Uploads);
            Assert.AreEqual(1, server.Logins);
            Assert.AreEqual(1, server.Events.Count(e => e.StartsWith("quit#")));
        }

        [TestMethod, Timeout(30000)]
        public async Task SameUserSessionsAuthenticateAndCloseIndependently()
        {
            using (var first = await RemoteFileTransfer.OpenAsync(settings, "example"))
            {
                using (var second = await RemoteFileTransfer.OpenAsync(settings, "updated"))
                    await second.UploadAsync(file, "/data/second");
                await WaitForClose(1);
                await first.UploadAsync(file, "/data/first");
            }
            await WaitForClose(0);
            Assert.AreEqual(2, server.Logins);
            CollectionAssert.Contains(server.Events.ToArray(), "login#2:demo/v2");
            CollectionAssert.Contains(server.Events.ToArray(), "store#1");
        }

        [DataTestMethod, Timeout(30000)]
        [DataRow(false, false)]
        [DataRow(true, false)]
        [DataRow(false, true)]
        [DataRow(true, true)]
        public async Task RecoversAfterIdleDisconnect(bool send421, bool download)
        {
            using (var ftp = await RemoteFileTransfer.OpenAsync(settings, "example"))
            {
                await ftp.UploadAsync(file, "/data/start");
                await server.ExpireAsync(send421);
                if (download)
                {
                    File.WriteAllText(file, "old");
                    await ftp.DownloadAsync("/data/start", file);
                    CollectionAssert.AreEqual(payload, File.ReadAllBytes(file));
                }
                else await ftp.UploadAsync(file, "/data/next");
            }
            await WaitForClose(0);
            Assert.AreEqual(2, server.Logins);
            Assert.AreEqual(download ? 1 : 2, server.Commands);
            Assert.AreEqual(2, server.Uploads + server.Downloads);
        }

        [TestMethod, Timeout(30000)]
        public async Task RejectionDoesNotRepeatStorOrLoginAtDispose()
        {
            server.RejectWrite = true;
            using (var ftp = await RemoteFileTransfer.OpenAsync(settings, "example"))
                await Assert.ThrowsExceptionAsync<WebException>(() => ftp.UploadAsync(file, "/data/rejected"));
            await WaitForClose(0);
            Assert.AreEqual(1, server.Commands);
            Assert.AreEqual(0, server.Uploads);
            Assert.AreEqual(1, server.Logins);
        }
    }
}
