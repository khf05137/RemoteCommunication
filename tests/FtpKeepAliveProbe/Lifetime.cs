using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Common.Net.Providers;

partial class Program
{
    static TransferSettings Settings(LoopbackServer server, string user = "demo") =>
        new TransferSettings { Assembly = "FtpBaseline.dll", Type = "Common.Net.Providers.BaselineFtpProvider",
            Host = "127.0.0.1",
            Port = server.Port, User = user, TimeoutMs = 5000 };

    static void Trace(LoopbackServer server, string label)
    {
        Console.WriteLine($"LIFE {label}: {string.Join(" ", server.Events)}");
        server.Report("COUNTS", label);
    }

    static async Task ProbeLifetimeAsync(string file, byte[] payload)
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"LIFE trial={i}");
            foreach (bool status in new[] { false, true })
            using (var server = new LoopbackServer(payload))
            using (var session = await RemoteFileTransfer.OpenAsync(Settings(server), "example"))
            {
                await session.UploadAsync(file, "/data/first.bin");
                await server.ExpireAsync(status);
                string label = status ? "idle-421" : "idle-fin";
                for (int j = 1; j <= 2; j++)
                {
                    // Distinct files, never retry a failed transfer implicitly in the probe.
                    var result = "ok";
                    int before = server.Uploads;
                    try { await session.UploadAsync(file, $"/data/next{j}.bin"); }
                    catch (WebException e) { result = e.Status.ToString(); }
                    catch (IOException) { result = "IOException"; }
                    catch (TimeoutException) { result = "Timeout"; }
                    // Record the framework failure on a stale stream without masking unrelated errors.
                    catch (NullReferenceException e) when (e.StackTrace?.Contains("FtpWebRequest.EndGetRequestStream") == true)
                    { result = "NullReferenceException@EndGetRequestStream"; }
                    if (result == "ok" && server.Uploads != before + 1)
                        throw new InvalidDataException("Unexpected upload count.");
                    Trace(server, $"{label}-{j}-{result}");
                }
            }

            using (var server = new LoopbackServer(payload))
            {
                await SendOnce(server, file, "demo", "example");
                await SendOnce(server, file, "demo", "example");
                await SendOnce(server, file, "other", "example");
                await SendOnce(server, file, "demo", "updated");
                await SendOnce(server, file, "demo", "example");
                Trace(server, "credentials");
                if (server.Uploads != 5) throw new InvalidDataException();
            }

            // Direct framework probes vary the connection group and final PWD only.
            using (var server = new LoopbackServer(payload))
            {
                var point = await Pwd(server, "A", true);
                await Pwd(server, "B", true);
                await Pwd(server, "A", true);
                Trace(server, "groups-ABA");
                bool closed = point.CloseConnectionGroup("A");
                await Task.Delay(1000);
                Trace(server, "close-A-" + closed);
                await Pwd(server, "B", true);
                await Pwd(server, "A", true);
                Trace(server, "after-close-BA");
                await Pwd(server, "A", false);
                await Task.Delay(300);
                Trace(server, "final-pwd-A-false");
                await Pwd(server, "B", true);
                await Pwd(server, "A", true);
                Trace(server, "after-final-BA");
            }
        }
    }

    static async Task SendOnce(LoopbackServer server, string file, string user, string password)
    {
        using (var session = await RemoteFileTransfer.OpenAsync(Settings(server, user), password))
            await session.UploadAsync(file, "/data/file.bin");
    }

    static async Task<ServicePoint> Pwd(LoopbackServer server, string group, bool keep)
    {
        var request = (FtpWebRequest)WebRequest.Create($"ftp://127.0.0.1:{server.Port}/");
        request.Proxy = null;
        request.Credentials = new NetworkCredential("demo", "example");
        request.Method = WebRequestMethods.Ftp.PrintWorkingDirectory;
        request.ConnectionGroupName = group;
        request.KeepAlive = keep;
        request.Timeout = 5000;
        var point = request.ServicePoint;
        using (var response = await request.GetResponseAsync()) { }
        return point;
    }
}
