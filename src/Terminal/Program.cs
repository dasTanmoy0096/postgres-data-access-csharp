namespace Terminal;

using System.Threading.Tasks;

using Console = System.Console;
using SystemService = Logic.Services.SystemService;

internal sealed class Program {
    private Program() { }

    internal static async Task Main() {
        Console.WriteLine("Cross-Platform Fleet Telemetry & Analytics System/.NET(C#)");
        Console.WriteLine("==========================================================\n");

        SystemService systemService = new();
        Task<bool> connectivityTask = systemService.VerifyDatabaseConnectivityAsync();

        Console.WriteLine("Verifying database connectivity...");

        bool isConnected = await connectivityTask;
        Console.WriteLine("Database connectivity: " + isConnected);
    }
}
