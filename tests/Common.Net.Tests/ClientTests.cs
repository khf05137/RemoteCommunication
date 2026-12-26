using System;
using System.IO;
using System.Threading.Tasks;
using Common.Net;
using Common.Net.Providers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ClientTests
{
    [TestClass]
    public class StandaloneTests
    {
        [TestMethod]
        public void ClientsShareOneAssemblyAndNamespace()
        {
            var assembly = typeof(RemoteShell).Assembly;
            foreach (var dependency in assembly.GetReferencedAssemblies())
                Assert.IsFalse(dependency.Name == "Common.Net.SshNet" || dependency.Name == "Renci.SshNet",
                    dependency.Name);
            foreach (var type in new[] { typeof(TelnetClient), typeof(FtpClient), typeof(FileTransferClient) })
            {
                Assert.AreEqual("Common.Net", type.Namespace);
                Assert.AreSame(assembly, type.Assembly);
            }
        }

        [TestMethod]
        public async Task MissingSshPluginFailsOnlyWhenSelected()
        {
            using (var shell = await RemoteShell.OpenAsync(new RemoteSettings { Protocol = "Mock" }, null))
                Assert.IsNotNull(shell);
            var ssh = await Assert.ThrowsExceptionAsync<FileNotFoundException>(() =>
                RemoteShell.OpenAsync(new RemoteSettings { Protocol = "SSH" }, null));
            var scp = await Assert.ThrowsExceptionAsync<FileNotFoundException>(() =>
                RemoteFileTransfer.OpenAsync(new TransferSettings { Protocol = "SCP" }, null));
            Assert.AreEqual("Common.Net.SshNet.dll", Path.GetFileName(ssh.FileName));
            Assert.AreEqual(ssh.FileName, scp.FileName);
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
