using System;
using System.IO;
using System.Threading.Tasks;
using Common.Net;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClientTests
{
    [TestClass]
    public class StandaloneTests
    {
        [TestMethod]
        public void ClientsDoNotReferenceProvidersOrContracts()
        {
            Assert.AreEqual("Common.Net.Telnet", typeof(TelnetClient).Assembly.GetName().Name);
            foreach (var type in new[] { typeof(TelnetClient), typeof(SshClient), typeof(FtpClient),
                typeof(ScpClient), typeof(FileTransferClient) })
            {
                Assert.AreEqual("Common.Net", type.Namespace);
                foreach (var dependency in type.Assembly.GetReferencedAssemblies())
                    Assert.IsFalse(dependency.Name.StartsWith("Common.Net.Providers", StringComparison.Ordinal), dependency.Name);
            }
        }

        [TestMethod]
        public async Task RequireHostKeyBeforeConnecting()
        {
            await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
                SshClient.OpenAsync("127.0.0.1", "demo", "example", ""));
            await Assert.ThrowsExceptionAsync<ArgumentException>(() =>
                ScpClient.OpenAsync("127.0.0.1", "demo", "example", ""));
        }

        [TestMethod, Timeout(30000)]
        public async Task DirectFtpReusesLogin()
        {
            var payload = new byte[] { 0, 255, 65, 10 };
            using (var server = new global::Program.LoopbackServer(payload))
            {
                var file = Path.GetTempFileName();
                try
                {
                    File.WriteAllBytes(file, payload);
                    using (var ftp = await FtpClient.OpenAsync("127.0.0.1", "demo", "example", server.Port, 5000))
                    {
                        await ftp.UploadAsync(file, "/data/a.bin");
                        File.WriteAllText(file, "old");
                        await ftp.DownloadAsync("/data/a.bin", file);
                    }
                    CollectionAssert.AreEqual(payload, File.ReadAllBytes(file));
                    Assert.AreEqual(1, server.Uploads);
                    Assert.AreEqual(1, server.Logins);
                }
                finally { File.Delete(file); }
            }
        }
    }
}
