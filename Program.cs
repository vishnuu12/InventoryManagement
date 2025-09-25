using InventoryManagement;
using Microsoft.AspNetCore;

namespace InventoryManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            BuildWebHost(args).Run();
        }
        public static IWebHost BuildWebHost(string[] args) =>
    WebHost.CreateDefaultBuilder(args)
        .UseKestrel()
        .UseContentRoot(Directory.GetCurrentDirectory())
        .UseIISIntegration()
        .UseIIS()
        .UseStartup<Startup>()
        .Build();

    }
}