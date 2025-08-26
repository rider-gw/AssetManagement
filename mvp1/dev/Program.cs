using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Linq;

class Program
{
    static int Main(string[] args)
    {
        // Default MySQL port
        int port = 3306;

        // Allow port override via command line args
        if (args.Length > 0 && int.TryParse(args[0], out int parsedPort))
        {
            port = parsedPort;
        }

        bool isMySqlRunning = IsPortInUse(port);

        if (isMySqlRunning)
        {
            Console.WriteLine($"✅ MySQL appears to be running on port {port}.");
            return 1;
        }
        else
        {
            Console.WriteLine($"❌ No process is listening on port {port}. MySQL may not be running.");
            return 2;
        }
    }

    static bool IsPortInUse(int port)
    {
        IPGlobalProperties ipProperties = IPGlobalProperties.GetIPGlobalProperties();
        IPEndPoint[] tcpListeners = ipProperties.GetActiveTcpListeners();

        return tcpListeners.Any(endpoint => endpoint.Port == port);
    }
}
