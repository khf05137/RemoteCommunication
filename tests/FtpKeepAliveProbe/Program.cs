using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using KnowledgeCommunication;

partial class Program
{
    static async Task Main(string[] args)
    {
        var file = Path.GetTempFileName();
        try
        {
            var payload = new byte[1024];
            new Random(42).NextBytes(payload);
            File.WriteAllBytes(file, payload);
            for (int trial = 1; trial <= 3; trial++)
            using (var server = new LoopbackServer(payload))
            {
                var settings = new TransferSettings
                {
                    Protocol = "FTP", Host = "127.0.0.1", Port = server.Port,
                    User = "demo", TimeoutMs = 10000
                };
                string label = $"FTP-PROBE keep={args[0]} trial={trial}";
                var watch = Stopwatch.StartNew();
                using (var ftp = await RemoteFileTransfer.OpenAsync(settings, "example"))
                {
                    for (int i = 0; i < 100; i++)
                        await ftp.UploadAsync(file, "/data/" + i + ".bin");
                    watch.Stop();
                    server.Report(label, "batch", watch.ElapsedMilliseconds);
                }

                await Task.Delay(1000);
                server.Report(label, "disposed");
                if (server.Uploads != 100) throw new IOException("Incomplete batch.");

                using (var next = await RemoteFileTransfer.OpenAsync(settings, "example"))
                    await next.UploadAsync(file, "/data/again.bin");
                await Task.Delay(150);
                server.Report(label, "reopened");
                if (server.Uploads != 101) throw new IOException("Missing final upload.");
            }
            if (bool.Parse(args[0]))
                await ProbeLifetimeAsync(file, payload);
        }
        finally { File.Delete(file); }
    }
}
