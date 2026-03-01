namespace Logic.Services;

using System.Threading.Tasks;

using DatabaseService = Data.Services.DatabaseService;

public sealed class SystemService {
    private readonly DatabaseService databaseService;

    public SystemService() {
        databaseService = new DatabaseService();
    }

    public async Task<bool> VerifyDatabaseConnectivityAsync() {
        bool isConnected = await databaseService.VerifyConnectivityAsync();
        return isConnected;
    }
}
