using System;
using System.Threading.Tasks;
using KnowledgeCommunication;

class Program
{
    static async Task<int> Main(string[] args)
    {
        if (args.Length != 4 || (args[1] != "put" && args[1] != "get"))
        {
            Console.Error.WriteLine("RemoteFileTransferDemo config.xml put|get source destination");
            return 2;
        }
        var settings = TransferSettings.Load(args[0]);
        using (var transfer = await RemoteFileTransfer.OpenAsync(settings,
            Environment.GetEnvironmentVariable("REMOTE_PASSWORD")))
        {
            if (args[1] == "put") await transfer.UploadAsync(args[2], args[3]);
            else await transfer.DownloadAsync(args[2], args[3]);
        }
        return 0;
    }
}
