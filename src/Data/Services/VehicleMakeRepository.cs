namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using VehicleMake = Models.VehicleMake;

public sealed class VehicleMakeRepository {
    private readonly DbDataSource dataSource;

    public VehicleMakeRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(VehicleMake vehicleMake) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO vehicle_makes" +
            " (make_name, country_of_origin)" +
            " VALUES (@make_name, @country_of_origin)" +
            " RETURNING vehicle_make_id";

        BindParameters(command, vehicleMake, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long vehicleMakeId = await dataReader.GetFieldValueAsync<long>(0);
        return vehicleMakeId;
    }

    public async Task<VehicleMake?> FindByIdAsync(long vehicleMakeId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT vehicle_make_id, make_name, country_of_origin, created_at" +
            " FROM vehicle_makes" +
            " WHERE vehicle_make_id = @vehicle_make_id";

        StaticUtilities.AddParameter(command, "@vehicle_make_id", vehicleMakeId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        VehicleMake vehicleMake = await MapRowAsync(dataReader);
        return vehicleMake;
    }

    public async Task<List<VehicleMake>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT vehicle_make_id, make_name, country_of_origin, created_at" +
            " FROM vehicle_makes" +
            " ORDER BY vehicle_make_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<VehicleMake> vehicleMakes = [];
        while (await dataReader.ReadAsync()) {
            VehicleMake vehicleMake = await MapRowAsync(dataReader);
            vehicleMakes.Add(vehicleMake);
        }

        return vehicleMakes;
    }

    public async Task<bool> UpdateAsync(VehicleMake vehicleMake) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE vehicle_makes" +
            " SET make_name = @make_name," +
            " country_of_origin = @country_of_origin" +
            " WHERE vehicle_make_id = @vehicle_make_id";

        BindParameters(command, vehicleMake, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long vehicleMakeId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM vehicle_makes" +
            " WHERE vehicle_make_id = @vehicle_make_id";

        StaticUtilities.AddParameter(command, "@vehicle_make_id", vehicleMakeId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, VehicleMake vehicleMake, bool includeId) {
        StaticUtilities.AddParameter(command, "@make_name", vehicleMake.MakeName, DbType.String);
        StaticUtilities.AddParameter(command, "@country_of_origin", vehicleMake.CountryOfOrigin, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@vehicle_make_id", vehicleMake.VehicleMakeId, DbType.Int64);
        }
    }

    private static async Task<VehicleMake> MapRowAsync(DbDataReader dataReader) {
        VehicleMake vehicleMake = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<string>(1),
            await dataReader.IsDBNullAsync(2) ? null : await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.GetFieldValueAsync<DateTime>(3)
        );
        return vehicleMake;
    }
}
