using System;
using System.IO;
using System.Threading.Tasks;
using KnowledgeCommunication;

class Program
{
    static async Task Main(string[] args)
    {
        var settings = RemoteSettings.Load(args.Length > 0 ? args[0] :
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "remote.xml"));
        var password = Environment.GetEnvironmentVariable("REMOTE_PASSWORD");
        using (var shell = await RemoteShell.OpenAsync(settings, password))
        {
            await RemoteShellDemo.DirectoryListing.RunAsync(shell, Console.WriteLine);
        }
    }
}
