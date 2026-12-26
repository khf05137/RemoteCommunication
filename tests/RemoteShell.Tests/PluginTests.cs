using System;
using System.IO;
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
            options.Assembly = "Common.Net.dll";
            options.Type = "Common.Net.Providers." + protocol + "Provider";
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
                Assert.AreEqual("Common.Net", shell.GetType().Assembly.GetName().Name);
                Assert.AreEqual("/tmp", (await shell.ExecuteAsync("pwd")).Output[0]);
            }
        }

        [TestMethod]
        public void AllBuiltInProvidersShareOneAssemblyAndNamespace()
        {
            var assembly = typeof(RemoteShell).Assembly;
            Assert.AreEqual("Common.Net", assembly.GetName().Name);
            foreach (var type in new[] { typeof(RemoteShell), typeof(RemoteFileTransfer),
                typeof(IRemoteShellProvider), typeof(IFileTransferProvider), typeof(TelnetProvider),
                typeof(SshProvider), typeof(FtpProvider), typeof(ScpProvider),
                typeof(MockShellProvider), typeof(MockFileTransferProvider) })
            {
                Assert.AreSame(assembly, type.Assembly);
                Assert.AreEqual("Common.Net.Providers", type.Namespace);
            }
        }

        [TestMethod]
        public async Task RejectsTransferProviderAsShell()
        {
            var settings = new RemoteSettings { Assembly = "Common.Net.dll", Type = typeof(FtpProvider).FullName };
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => RemoteShell.OpenAsync(settings, null));
        }

        [DataTestMethod]
        [DataRow("../Common.Net.dll")]
        [DataRow(@"..\Common.Net.dll")]
        [DataRow(@"C:\Common.Net.dll")]
        [DataRow("Common.Net.exe")]
        [DataRow((string)null)]
        public async Task RejectsInvalidPluginName(string file)
        {
            var s = new RemoteSettings { Assembly = file, Type = "Common.Net.Providers.MockShellProvider" };
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => RemoteShell.OpenAsync(s, null));
        }

        [TestMethod]
        public async Task InvalidSettingsNeverFallBackToAnotherProvider()
        {
            var s = new RemoteSettings { Assembly = "Absent.dll", Type = "Missing.Provider" };
            await Assert.ThrowsExceptionAsync<FileNotFoundException>(() => RemoteShell.OpenAsync(s, null));
            s.Assembly = "Common.Net.dll";
            await Assert.ThrowsExceptionAsync<TypeLoadException>(() => RemoteShell.OpenAsync(s, null));
            s.Protocol = "SSH";
            await Assert.ThrowsExceptionAsync<ArgumentException>(() => RemoteShell.OpenAsync(s, null));
        }
    }
}
