using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Comparison;
using Common.Net.Providers;

partial class Program
{
    static readonly byte[] payload = new byte[1024];
    static string input, output;
    static int errors;

    static async Task Main()
    {
        input = Path.GetTempFileName();
        output = Path.GetTempFileName();
        new Random(42).NextBytes(payload);
        File.WriteAllBytes(input, payload);
        try
        {
            var names = new[] { "baseline", "pooled", "fluent", "openWrite" };
            for (int trial = 0; trial <= 3; trial++)
                for (int k = 0; k < names.Length; k++)
                {
                    string name = names[(k + trial) % names.Length];
                    await Measure(name, trial, "batch", Batch);
                }

            foreach (var name in names.Skip(1))
            for (int trial = 1; trial <= 3; trial++)
            {
                await Measure(name, trial, "sessions", Sessions);
                foreach (var action in new[] { "put", "get", "close" })
                foreach (var status in new[] { false, true })
                    await Measure(name, trial, action + (status ? "-421" : "-fin"),
                        (p, s) => Idle(p, s, action, status));
                await Measure(name, trial, "reject550", Reject);
            }
            if (errors != 0) throw new Exception("Fixture or integrity failures: " + errors);
        }
        finally { File.Delete(input); File.Delete(output); }
    }

    static Task<IFileTransfer> Open(IFileTransferProvider p, LoopbackServer s, string user = "demo", string pw = "example")
        => p.OpenAsync(new TransferSettings { Host = "127.0.0.1", Port = s.Port, User = user, TimeoutMs = 5000 },
            pw, CancellationToken.None);

    static async Task Measure(string name, int trial, string scenario,
        Func<IFileTransferProvider, LoopbackServer, Task<string>> run)
    {
        using (var server = new LoopbackServer(payload))
        {
            IFileTransferProvider provider;
            if (name == "baseline") provider = new Common.Net.Providers.FileTransfer.FtpProvider();
            else if (name == "pooled") provider = new PooledProvider();
            else provider = new FluentProvider(name == "openWrite");
            string result;
            try { result = await run(provider, server); }
            catch (Exception e)
            {
                result = "unexpected=" + e.GetType().Name;
                Console.WriteLine(e);
                errors++;
            }
            await Task.Delay(200);
            var pooled = provider as PooledProvider;
            server.Report($"CMP {name} {trial} {scenario} {result} retry={pooled?.Retries ?? 0} " +
                $"closeErrors={pooled?.CloseErrors ?? 0} storCmd={server.Commands} read={server.Downloads}", "end");
            if (scenario == "sessions") Console.WriteLine("IDS " + name + " " + string.Join(" ", server.Events));
        }
    }

    static async Task<string> Batch(IFileTransferProvider provider, LoopbackServer server)
    {
        var watch = Stopwatch.StartNew();
        using (var client = await Open(provider, server))
            for (int i = 0; i < 100; i++)
                await client.UploadAsync(input, "/data/" + i + ".bin");
        watch.Stop();
        if (server.Uploads != 100 || server.Commands != 100) throw new InvalidDataException();
        return "elapsed=" + watch.ElapsedMilliseconds;
    }

    static async Task<string> Sessions(IFileTransferProvider p, LoopbackServer server)
    {
        using (var a = await Open(p, server))
        {
            await a.UploadAsync(input, "/data/a");
            using (var b = await Open(p, server, "demo", "updated"))
                await b.UploadAsync(input, "/data/b");
            await a.UploadAsync(input, "/data/c");
        }
        using (var other = await Open(p, server, "other"))
            await other.UploadAsync(input, "/data/d");
        using (var again = await Open(p, server))
            await again.UploadAsync(input, "/data/e");
        if (server.Uploads != 5) throw new InvalidDataException();
        return "ok";
    }

    static async Task<string> Idle(IFileTransferProvider p, LoopbackServer server, string action, bool status)
    {
        string result = "ok";
        var client = await Open(p, server);
        try
        {
            await client.UploadAsync(input, "/data/start");
            await server.ExpireAsync(status);
            try
            {
                if (action == "put") await client.UploadAsync(input, "/data/next");
                if (action == "get")
                {
                    File.WriteAllBytes(output, new byte[] { 1 });
                    await client.DownloadAsync("/data/start", output);
                }
            }
            catch (Exception e) { result = e.GetType().Name; }
            if (result == "ok" && action == "get" && !File.ReadAllBytes(output).SequenceEqual(payload))
                throw new InvalidDataException();
            if (result == "ok" && action == "put" && server.Uploads != 2)
                throw new InvalidDataException();
        }
        finally
        {
            try { client.Dispose(); }
            catch (Exception e) { result += "/dispose-" + e.GetType().Name; }
        }
        return result;
    }

    static async Task<string> Reject(IFileTransferProvider p, LoopbackServer server)
    {
        server.RejectWrite = true;
        using (var client = await Open(p, server))
        {
            try { await client.UploadAsync(input, "/data/rejected"); }
            catch (Exception e) when (server.Commands == 1 && server.Uploads == 0)
            { return "rejected-" + e.GetType().Name; }
        }
        throw new InvalidDataException("Write should have failed once.");
    }
}
