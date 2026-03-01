namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using MaintenanceType = Models.MaintenanceType;

public sealed class MaintenanceTypeRepository {
    private readonly DbDataSource dataSource;

    public MaintenanceTypeRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(MaintenanceType maintenanceType) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO maintenance_types" +
            " (maintenance_type_name, maintenance_category, typical_interval_km," +
            " typical_interval_months, typical_cost_estimate, description)" +
            " VALUES (@maintenance_type_name, @maintenance_category, @typical_interval_km," +
            " @typical_interval_months, @typical_cost_estimate, @description)" +
            " RETURNING maintenance_type_id";

        BindParameters(command, maintenanceType, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long maintenanceTypeId = await dataReader.GetFieldValueAsync<long>(0);
        return maintenanceTypeId;
    }

    public async Task<MaintenanceType?> FindByIdAsync(long maintenanceTypeId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT maintenance_type_id, maintenance_type_name, maintenance_category," +
            " typical_interval_km, typical_interval_months, typical_cost_estimate," +
            " description, created_at" +
            " FROM maintenance_types" +
            " WHERE maintenance_type_id = @maintenance_type_id";

        StaticUtilities.AddParameter(command, "@maintenance_type_id", maintenanceTypeId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        MaintenanceType maintenanceType = await MapRowAsync(dataReader);
        return maintenanceType;
    }

    public async Task<List<MaintenanceType>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT maintenance_type_id, maintenance_type_name, maintenance_category," +
            " typical_interval_km, typical_interval_months, typical_cost_estimate," +
            " description, created_at" +
            " FROM maintenance_types" +
            " ORDER BY maintenance_type_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<MaintenanceType> maintenanceTypes = [];
        while (await dataReader.ReadAsync()) {
            MaintenanceType maintenanceType = await MapRowAsync(dataReader);
            maintenanceTypes.Add(maintenanceType);
        }
        return maintenanceTypes;
    }

    public async Task<bool> UpdateAsync(MaintenanceType maintenanceType) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE maintenance_types" +
            " SET maintenance_type_name = @maintenance_type_name," +
            " maintenance_category = @maintenance_category," +
            " typical_interval_km = @typical_interval_km," +
            " typical_interval_months = @typical_interval_months," +
            " typical_cost_estimate = @typical_cost_estimate," +
            " description = @description" +
            " WHERE maintenance_type_id = @maintenance_type_id";

        BindParameters(command, maintenanceType, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long maintenanceTypeId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM maintenance_types" +
            " WHERE maintenance_type_id = @maintenance_type_id";

        StaticUtilities.AddParameter(command, "@maintenance_type_id", maintenanceTypeId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, MaintenanceType maintenanceType, bool includeId) {
        StaticUtilities.AddParameter(command, "@maintenance_type_name", maintenanceType.MaintenanceTypeName, DbType.String);
        StaticUtilities.AddParameter(command, "@maintenance_category", maintenanceType.MaintenanceCategory, DbType.String);
        StaticUtilities.AddParameter(command, "@typical_interval_km", maintenanceType.TypicalIntervalKm, DbType.Int32);
        StaticUtilities.AddParameter(command, "@typical_interval_months", maintenanceType.TypicalIntervalMonths, DbType.Int32);
        StaticUtilities.AddParameter(command, "@typical_cost_estimate", maintenanceType.TypicalCostEstimate, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@description", maintenanceType.Description, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@maintenance_type_id", maintenanceType.MaintenanceTypeId, DbType.Int64);
        }
    }

    private static async Task<MaintenanceType> MapRowAsync(DbDataReader dataReader) {
        MaintenanceType maintenanceType = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<string>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<int>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<int>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.GetFieldValueAsync<DateTime>(7)
        );
        return maintenanceType;
    }
}
