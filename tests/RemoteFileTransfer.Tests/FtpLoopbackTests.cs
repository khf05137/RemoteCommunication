using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using KnowledgeCommunication;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TransferTests
{
    [TestClass]
    public class FtpLoopbackTests
    {
        [TestMethod, Timeout(30000)]
        public async Task PassiveBinaryRoundTripWithEscapedFileName()
        {
            var listener = new TcpListener(IPAddress.Loopback, 0);
            var local = Path.GetTempFileName();
            try
            {
                listener.Start();
                var settings = new TransferSettings
                {
                    Protocol = "FTP", Host = "127.0.0.1", User = "demo",
                    KeepAlive = false, // Legacy mode accepts PWD, STOR and RETR on separate connections.
                    Port = ((IPEndPoint)listener.LocalEndpoint).Port, TimeoutMs = 5000
                };
                var bytes = new byte[] { 0, 13, 10, 255, 127, 128 };
                File.WriteAllBytes(local, bytes);
                var server = ServeAsync(listener);
                using (var transfer = await RemoteFileTransfer.OpenAsync(settings, "example"))
                {
                    await transfer.UploadAsync(local, "/data/a #1%.bin");
                    File.WriteAllText(local, "replace");
                    await transfer.DownloadAsync("/data/a #1%.bin", local);
                }
                await server;
                CollectionAssert.AreEqual(bytes, File.ReadAllBytes(local));
            }
            finally { listener.Stop(); File.Delete(local); }
        }

        // Minimal loopback fixture for PWD, STOR and RETR. No filesystem on the server.
        static async Task ServeAsync(TcpListener listener)
        {
            var file = new MemoryStream();
            var passive = new TcpListener(IPAddress.Loopback, 0);
            passive.Start();
            int port = ((IPEndPoint)passive.LocalEndpoint).Port;
            try
            {
                for (int i = 0; i < 3; i++)
                using (var client = await listener.AcceptTcpClientAsync().ConfigureAwait(false))
                using (var stream = client.GetStream())
                using (var reader = new StreamReader(stream))
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\r\n" })
                {
                    writer.WriteLine("220 Ready");
                    string line;
                    while ((line = await reader.ReadLineAsync().ConfigureAwait(false)) != null)
                    {
                        var command = line.Split(' ')[0];
                        switch (command)
                        {
                            case "USER": writer.WriteLine("331 Password"); break;
                            case "PASS": writer.WriteLine("230 Welcome"); break;
                            case "OPTS": writer.WriteLine("200 UTF8"); break;
                            case "PWD": writer.WriteLine("257 \"/home/demo\""); break;
                            case "TYPE": writer.WriteLine(line == "TYPE I" ? "200 Binary" : "504 Binary only"); break;
                            case "CWD": writer.WriteLine("250 OK"); break;
                            case "PASV":
                                writer.WriteLine($"227 Entering Passive Mode (127,0,0,1,{port / 256},{port % 256})");
                                break;
                            case "STOR":
                            case "RETR":
                                if (!line.EndsWith("/data/a #1%.bin", StringComparison.Ordinal))
                                {
                                    writer.WriteLine("550 Unexpected path");
                                    break;
                                }
                                writer.WriteLine("150 Ready");
                                using (var data = await passive.AcceptTcpClientAsync().ConfigureAwait(false))
                                {
                                    if (command == "STOR")
                                        await data.GetStream().CopyToAsync(file).ConfigureAwait(false);
                                    else
                                    {
                                        file.Position = 0;
                                        await file.CopyToAsync(data.GetStream()).ConfigureAwait(false);
                                    }
                                }
                                writer.WriteLine("226 Complete");
                                break;
                            case "QUIT": writer.WriteLine("221 Bye"); break;
                            default: writer.WriteLine("502 Unsupported"); break;
                        }
                        if (command == "QUIT") break;
                    }
                }
            }
            finally { passive.Stop(); file.Dispose(); }
        }
    }
}
