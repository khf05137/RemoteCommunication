using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using KnowledgeCommunication;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace RemoteShellTests
{
    [TestClass]
    public class PluginTests
    {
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
            foreach (var name in new[] { "Telnet", "Renci.SshNet", "RemoteShell.Telnet",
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
            var s = new RemoteSettings { Assembly = file, Type = "RemoteShell.Mock.MockProvider" };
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
