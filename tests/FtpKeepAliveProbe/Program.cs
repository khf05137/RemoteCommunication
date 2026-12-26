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

    sealed class LoopbackServer : IDisposable
    {
        readonly TcpListener listener = new TcpListener(IPAddress.Loopback, 0);
        readonly ConcurrentDictionary<int, TcpClient> clients = new ConcurrentDictionary<int, TcpClient>();
        readonly byte[] expected;
        public readonly ConcurrentQueue<string> Events = new ConcurrentQueue<string>();

        public async Task ExpireAsync(bool sendStatus)
        {
            await Task.Delay(500);
            var peer = clients.Single();
            if (sendStatus)
            {
                var bytes = Encoding.ASCII.GetBytes("421 Idle timeout\r\n");
                await peer.Value.GetStream().WriteAsync(bytes, 0, bytes.Length);
            }
            peer.Value.Client.Shutdown(SocketShutdown.Send);
            await Task.Delay(250);
            peer.Value.Close();
            await Task.Delay(100);
        }

        volatile bool stopping;
        int connections, logins, dataConnections, uploads, quits, lastId;
        public int Port => ((IPEndPoint)listener.LocalEndpoint).Port;
        public int Uploads => Volatile.Read(ref uploads);

        public LoopbackServer(byte[] payload)
        {
            expected = payload;
            listener.Start();
            _ = AcceptAsync();
        }

        public void Report(string label, string phase, long ms = 0)
        {
            Console.WriteLine($"{label} phase={phase} control={connections} login={logins} " +
                $"data={dataConnections} stored={Uploads} quit={quits} open={clients.Count} lastId={lastId} ms={ms}");
        }

        async Task AcceptAsync()
        {
            try
            {
                while (!stopping)
                {
                    var client = await listener.AcceptTcpClientAsync();
                    int id = Interlocked.Increment(ref connections);
                    clients[id] = client;
                    _ = ServeAsync(client, id);
                }
            }
            catch (Exception) when (stopping) { }
        }

        async Task ServeAsync(TcpClient client, int id)
        {
            var passive = new TcpListener(IPAddress.Loopback, 0);
            try
            {
                client.NoDelay = true;
                using (var stream = client.GetStream())
                using (var reader = new StreamReader(stream))
                using (var writer = new StreamWriter(stream, new UTF8Encoding(false)) { NewLine = "\r\n", AutoFlush = true })
                {
                    writer.WriteLine("220 Loopback");
                    string line, user = "";
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        switch (line.Split(' ')[0])
                        {
                            case "USER": user = line.Substring(5); writer.WriteLine("331 Password"); break;
                            case "PASS":
                                // Only record labels for the two fixed synthetic fixture values.
                                var version = line == "PASS example" ? "v1" : "v2";
                                Events.Enqueue($"login#{id}:{user}/{version}");
                                Interlocked.Increment(ref logins);
                                writer.WriteLine("230 Welcome");
                                break;
                            case "OPTS": writer.WriteLine("200 UTF8"); break;
                            case "PWD": Events.Enqueue($"pwd#{id}"); writer.WriteLine("257 \"/home/demo\""); break;
                            case "TYPE": writer.WriteLine("200 Binary"); break;
                            case "CWD": writer.WriteLine("250 OK"); break;
                            case "PASV":
                                passive.Start();
                                int port = ((IPEndPoint)passive.LocalEndpoint).Port;
                                writer.WriteLine($"227 Passive (127,0,0,1,{port / 256},{port % 256})");
                                break;
                            case "STOR":
                                writer.WriteLine("150 Ready");
                                using (var data = await passive.AcceptTcpClientAsync())
                                using (var buffer = new MemoryStream())
                                {
                                    Interlocked.Increment(ref dataConnections);
                                    await data.GetStream().CopyToAsync(buffer);
                                    if (!buffer.ToArray().SequenceEqual(expected))
                                        throw new IOException("Payload mismatch.");
                                }
                                passive.Stop();
                                Events.Enqueue($"store#{id}");
                                lastId = id;
                                Interlocked.Increment(ref uploads);
                                writer.WriteLine("226 Complete");
                                break;
                            case "QUIT":
                                Events.Enqueue($"quit#{id}");
                                Interlocked.Increment(ref quits);
                                writer.WriteLine("221 Bye");
                                return;
                            default: writer.WriteLine("502 Unsupported"); break;
                        }
                    }
                }
            }
            catch (Exception ex) { if (!stopping) Console.Error.WriteLine(ex.Message); }
            finally
            {
                passive.Stop();
                client.Close();
                clients.TryRemove(id, out _);
                Events.Enqueue($"closed#{id}");
            }
        }

        public void Dispose()
        {
            stopping = true;
            listener.Stop();
            foreach (var client in clients.Values) client.Close();
        }
    }
}
