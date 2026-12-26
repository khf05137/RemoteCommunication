using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace KnowledgeCommunication
{
    public interface IRemoteShell : IDisposable
    {
        Task<CommandResult> ExecuteAsync(string command, int timeoutMs = 10000,
            CancellationToken cancellationToken = default(CancellationToken));
    }

    public sealed class CommandResult
    {
        public string[] Output { get; }
        public string RawLog { get; }

        public CommandResult(string[] output, string rawLog = "")
        {
            Output = output ?? throw new ArgumentNullException(nameof(output));
            RawLog = rawLog ?? throw new ArgumentNullException(nameof(rawLog));
        }
    }

    [XmlRoot("Remote")]
    public sealed class RemoteSettings
    {
        [XmlAttribute] public string Protocol { get; set; }
        public string Host { get; set; }
        [XmlAttribute] public string Assembly { get; set; }
        [XmlAttribute] public string Type { get; set; }
        public int? Port { get; set; }
        public string DataSource { get; set; }
        [XmlIgnore] public string ConfigurationDirectory { get; private set; }
        [XmlAnyElement] public XmlElement[] Options { get; set; }
        public string User { get; set; }
        public int TelnetPort { get; set; } = 23;
        public int SshPort { get; set; } = 22;
        public string LoginPrompt { get; set; } = "$";
        public string HostKeySha256 { get; set; }
        public bool StripEcho { get; set; } = true;

        [XmlElement("Reply")] public MockReply[] Replies { get; set; }

        public static RemoteSettings Load(string path)
        {
            using (var reader = XmlReader.Create(path, new XmlReaderSettings
                { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
            {
                var settings = (RemoteSettings)new XmlSerializer(typeof(RemoteSettings)).Deserialize(reader);
                settings.ConfigurationDirectory = Path.GetDirectoryName(Path.GetFullPath(path));
                return settings;
            }
        }
    }

    public sealed class MockReply
    {
        [XmlAttribute] public string Command { get; set; }
        [XmlElement("Line")] public string[] Lines { get; set; }
        public string RawLog { get; set; }
    }

    public interface IRemoteShellProvider
    {
        Task<IRemoteShell> OpenAsync(RemoteSettings settings, string password, CancellationToken token);
    }
}
