namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using Fleet = Models.Fleet;

public sealed class FleetRepository {
    private readonly DbDataSource dataSource;

    public FleetRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(Fleet fleet) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO fleets" +
            " (organization_id, fleet_name, fleet_code, fleet_type, description," +
            " manager_name, manager_email, manager_phone, is_active)" +
            " VALUES (@organization_id, @fleet_name, @fleet_code, @fleet_type, @description," +
            " @manager_name, @manager_email, @manager_phone, @is_active)" +
            " RETURNING fleet_id";

        BindParameters(command, fleet, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long fleetId = await dataReader.GetFieldValueAsync<long>(0);
        return fleetId;
    }

    public async Task<Fleet?> FindByIdAsync(long fleetId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT fleet_id, organization_id, fleet_name, fleet_code, fleet_type," +
            " description, manager_name, manager_email, manager_phone, is_active," +
            " created_at, updated_at" +
            " FROM fleets" +
            " WHERE fleet_id = @fleet_id";

        StaticUtilities.AddParameter(command, "@fleet_id", fleetId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        Fleet fleet = await MapRowAsync(dataReader);
        return fleet;
    }

    public async Task<List<Fleet>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT fleet_id, organization_id, fleet_name, fleet_code, fleet_type," +
            " description, manager_name, manager_email, manager_phone, is_active," +
            " created_at, updated_at" +
            " FROM fleets" +
            " ORDER BY fleet_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<Fleet> fleets = [];
        while (await dataReader.ReadAsync()) {
            Fleet fleet = await MapRowAsync(dataReader);
            fleets.Add(fleet);
        }
        return fleets;
    }

    public async Task<bool> UpdateAsync(Fleet fleet) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE fleets" +
            " SET organization_id = @organization_id," +
            " fleet_name = @fleet_name," +
            " fleet_code = @fleet_code," +
            " fleet_type = @fleet_type," +
            " description = @description," +
            " manager_name = @manager_name," +
            " manager_email = @manager_email," +
            " manager_phone = @manager_phone," +
            " is_active = @is_active," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE fleet_id = @fleet_id";

        BindParameters(command, fleet, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long fleetId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM fleets" +
            " WHERE fleet_id = @fleet_id";

        StaticUtilities.AddParameter(command, "@fleet_id", fleetId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, Fleet fleet, bool includeId) {
        StaticUtilities.AddParameter(command, "@organization_id", fleet.OrganizationId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@fleet_name", fleet.FleetName, DbType.String);
        StaticUtilities.AddParameter(command, "@fleet_code", fleet.FleetCode, DbType.String);
        StaticUtilities.AddParameter(command, "@fleet_type", fleet.FleetType, DbType.String);
        StaticUtilities.AddParameter(command, "@description", fleet.Description, DbType.String);
        StaticUtilities.AddParameter(command, "@manager_name", fleet.ManagerName, DbType.String);
        StaticUtilities.AddParameter(command, "@manager_email", fleet.ManagerEmail, DbType.String);
        StaticUtilities.AddParameter(command, "@manager_phone", fleet.ManagerPhone, DbType.String);
        StaticUtilities.AddParameter(command, "@is_active", fleet.IsActive, DbType.Boolean);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@fleet_id", fleet.FleetId, DbType.Int64);
        }
    }

    private static async Task<Fleet> MapRowAsync(DbDataReader dataReader) {
        Fleet fleet = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<string>(8),
            await dataReader.GetFieldValueAsync<bool>(9),
            await dataReader.GetFieldValueAsync<DateTime>(10),
            await dataReader.GetFieldValueAsync<DateTime>(11)
        );
        return fleet;
    }
}
