namespace Data.Services;

using System.Threading.Tasks;

using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;

public sealed class DatabaseService {
    private readonly DbDataSource dataSource;

    public DatabaseService() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<bool> VerifyConnectivityAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText = "SELECT 1";
        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasResult = await dataReader.ReadAsync();
        return hasResult;
    }
}
