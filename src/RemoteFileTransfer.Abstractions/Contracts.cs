using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace KnowledgeCommunication
{
    public interface IFileTransfer : IDisposable
    {
        Task UploadAsync(string localPath, string remotePath, CancellationToken token = default(CancellationToken));
        Task DownloadAsync(string remotePath, string localPath, CancellationToken token = default(CancellationToken));
    }

    public interface IFileTransferProvider
    {
        Task<IFileTransfer> OpenAsync(TransferSettings settings, string password, CancellationToken token);
    }

    [XmlRoot("Transfer")]
    public sealed class TransferSettings
    {
        [XmlAttribute] public string Protocol { get; set; }
        [XmlAttribute] public string Assembly { get; set; }
        [XmlAttribute] public string Type { get; set; }
        public string Host { get; set; }
        public string User { get; set; }
        public int? Port { get; set; }
        public int FtpPort { get; set; } = 21;
        public bool KeepAlive { get; set; } = true;
        public int ScpPort { get; set; } = 22;
        public int TimeoutMs { get; set; } = 30000;
        public string HostKeySha256 { get; set; }
        public string MockRoot { get; set; }
        [XmlIgnore] public string ConfigurationDirectory { get; private set; }
        [XmlAnyElement] public XmlElement[] Options { get; set; }

        public static TransferSettings Load(string path)
        {
            var full = Path.GetFullPath(path);
            using (var reader = XmlReader.Create(full, new XmlReaderSettings
                { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
            {
                var value = (TransferSettings)new XmlSerializer(typeof(TransferSettings)).Deserialize(reader);
                value.ConfigurationDirectory = Path.GetDirectoryName(full);
                return value;
            }
        }

        public void ValidateConnection(string password, int port)
        {
            if (string.IsNullOrWhiteSpace(Host) || string.IsNullOrWhiteSpace(User))
                throw new ArgumentException("Host and User are required.");
            if (password == null) throw new ArgumentNullException(nameof(password));
            if (port < 1 || port > 65535 || TimeoutMs <= 0)
                throw new ArgumentException("Invalid port or timeout.");
        }
    }
}
