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
            options.Assembly = "RemoteShell." + protocol + ".dll";
            options.Type = "Common.Net.Providers.Shell." + protocol + "Provider";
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
                Assert.AreEqual("RemoteShell.Mock", shell.GetType().Assembly.GetName().Name);
                Assert.AreEqual("/tmp", (await shell.ExecuteAsync("pwd")).Output[0]);
            }
        }

        [TestMethod]
        public void LoaderReferencesNoTransports()
        {
            var names = typeof(RemoteShell).Assembly.GetReferencedAssemblies().Select(a => a.Name).ToArray();
            foreach (var name in new[] { "Common.Net.Telnet", "Renci.SshNet", "RemoteShell.Telnet",
                "RemoteShell.Mock", "RemoteShell.Ssh" })
                CollectionAssert.DoesNotContain(names, name);
        }

        [DataTestMethod]
        [DataRow("../RemoteShell.Mock.dll")]
        [DataRow(@"..\RemoteShell.Mock.dll")]
        [DataRow(@"C:\RemoteShell.Mock.dll")]
        [DataRow("RemoteShell.Mock.exe")]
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
            s.Assembly = "RemoteShell.Mock.dll";
            await Assert.ThrowsExceptionAsync<TypeLoadException>(() => RemoteShell.OpenAsync(s, null));
            s.Protocol = "SSH";
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => RemoteShell.OpenAsync(s, null));
        }
    }
}
