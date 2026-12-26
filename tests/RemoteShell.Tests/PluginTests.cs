using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Common.Net.Providers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace RemoteShellTests
{
    [TestClass]
    public class PluginTests
    {
        [DataTestMethod]
        [DataRow("Telnet")]
        [DataRow("Ssh")]
        public async Task ResolvesBuiltInProviderBeforeConnection(string protocol)
        {
            // Lack of a host must reach the provider's validation without opening a socket.
            var options = new RemoteSettings { Protocol = protocol };
            var error = await Assert.ThrowsExceptionAsync<ArgumentException>(
                () => RemoteShell.OpenAsync(options, "example"));
            StringAssert.Contains(error.Message, "Host");

            options.Protocol = null;
            options.Assembly = "Common.Net.Providers." + protocol + ".dll";
            options.Type = "Common.Net.Providers." + protocol + "." + protocol + "Provider";
            var explicitError = await Assert.ThrowsExceptionAsync<ArgumentException>(
                () => RemoteShell.OpenAsync(options, "example"));
            Assert.AreEqual(error.Message, explicitError.Message);
        }

        [TestMethod]
        public async Task ExplicitProviderLoadsRepliesRelativeToXml()
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "remote.plugin.xml");
            using (var shell = await RemoteShell.OpenAsync(RemoteSettings.Load(path), null))
            {
                Assert.AreEqual("Common.Net.Providers.Mock", shell.GetType().Assembly.GetName().Name);
                Assert.AreEqual("/tmp", (await shell.ExecuteAsync("pwd")).Output[0]);
            }
        }

        [TestMethod]
        public void LoaderReferencesNoTransports()
        {
            var assembly = typeof(RemoteShell).Assembly;
            Assert.AreEqual("Common.Net.Providers", assembly.GetName().Name);
            Assert.AreSame(assembly, typeof(RemoteFileTransfer).Assembly);
            Assert.AreSame(assembly, typeof(IRemoteShellProvider).Assembly);
            Assert.AreSame(assembly, typeof(IFileTransferProvider).Assembly);
            var names = assembly.GetReferencedAssemblies().Select(a => a.Name).ToArray();
            Assert.IsFalse(names.Any(name => name.StartsWith("Common.Net.Providers.", StringComparison.Ordinal)));
            foreach (var name in new[] { "Common.Net.Telnet", "Common.Net.Ssh", "Common.Net.Ftp",
                "Common.Net.Scp", "Renci.SshNet" })
                CollectionAssert.DoesNotContain(names, name);
        }

        [DataTestMethod]
        [DataRow("../Common.Net.Providers.Mock.dll")]
        [DataRow(@"..\Common.Net.Providers.Mock.dll")]
        [DataRow(@"C:\Common.Net.Providers.Mock.dll")]
        [DataRow("Common.Net.Providers.Mock.exe")]
        [DataRow((string)null)]
        public async Task RejectsInvalidPluginName(string file)
        {
            var s = new RemoteSettings { Assembly = file, Type = "Common.Net.Providers.Mock.MockShellProvider" };
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => RemoteShell.OpenAsync(s, null));
        }

        [TestMethod]
        public async Task InvalidSettingsNeverFallBackToAnotherProvider()
        {
            var s = new RemoteSettings { Assembly = "Absent.dll", Type = "Missing.Provider" };
            await Assert.ThrowsExceptionAsync<FileNotFoundException>(() => RemoteShell.OpenAsync(s, null));
            s.Assembly = "Common.Net.Providers.Mock.dll";
            await Assert.ThrowsExceptionAsync<TypeLoadException>(() => RemoteShell.OpenAsync(s, null));
            s.Protocol = "SSH";
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => RemoteShell.OpenAsync(s, null));
        }
    }
}
