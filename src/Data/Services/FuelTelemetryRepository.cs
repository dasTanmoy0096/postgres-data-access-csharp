namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using FuelTelemetry = Models.FuelTelemetry;

public sealed class FuelTelemetryRepository {
    private readonly DbDataSource dataSource;

    public FuelTelemetryRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(FuelTelemetry fuelTelemetry) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO fuel_telemetry" +
            " (vehicle_id, telemetry_timestamp, fuel_level_liters, fuel_level_percent," +
            " fuel_rate_liters_per_hour, instantaneous_fuel_economy_kmpl," +
            " average_fuel_economy_kmpl, distance_to_empty_km)" +
            " VALUES (@vehicle_id, @telemetry_timestamp, @fuel_level_liters, @fuel_level_percent," +
            " @fuel_rate_liters_per_hour, @instantaneous_fuel_economy_kmpl," +
            " @average_fuel_economy_kmpl, @distance_to_empty_km)" +
            " RETURNING fuel_telemetry_id";

        BindParameters(command, fuelTelemetry, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long fuelTelemetryId = await dataReader.GetFieldValueAsync<long>(0);
        return fuelTelemetryId;
    }

    public async Task<FuelTelemetry?> FindByIdAsync(long fuelTelemetryId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT fuel_telemetry_id, vehicle_id, telemetry_timestamp," +
            " fuel_level_liters, fuel_level_percent, fuel_rate_liters_per_hour," +
            " instantaneous_fuel_economy_kmpl, average_fuel_economy_kmpl," +
            " distance_to_empty_km, created_at" +
            " FROM fuel_telemetry" +
            " WHERE fuel_telemetry_id = @fuel_telemetry_id";

        StaticUtilities.AddParameter(command, "@fuel_telemetry_id", fuelTelemetryId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        FuelTelemetry fuelTelemetry = await MapRowAsync(dataReader);
        return fuelTelemetry;
    }

    public async Task<List<FuelTelemetry>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT fuel_telemetry_id, vehicle_id, telemetry_timestamp," +
            " fuel_level_liters, fuel_level_percent, fuel_rate_liters_per_hour," +
            " instantaneous_fuel_economy_kmpl, average_fuel_economy_kmpl," +
            " distance_to_empty_km, created_at" +
            " FROM fuel_telemetry" +
            " ORDER BY fuel_telemetry_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<FuelTelemetry> fuelTelemetries = [];
        while (await dataReader.ReadAsync()) {
            FuelTelemetry fuelTelemetry = await MapRowAsync(dataReader);
            fuelTelemetries.Add(fuelTelemetry);
        }
        return fuelTelemetries;
    }

    public async Task<bool> UpdateAsync(FuelTelemetry fuelTelemetry) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE fuel_telemetry" +
            " SET vehicle_id = @vehicle_id," +
            " telemetry_timestamp = @telemetry_timestamp," +
            " fuel_level_liters = @fuel_level_liters," +
            " fuel_level_percent = @fuel_level_percent," +
            " fuel_rate_liters_per_hour = @fuel_rate_liters_per_hour," +
            " instantaneous_fuel_economy_kmpl = @instantaneous_fuel_economy_kmpl," +
            " average_fuel_economy_kmpl = @average_fuel_economy_kmpl," +
            " distance_to_empty_km = @distance_to_empty_km" +
            " WHERE fuel_telemetry_id = @fuel_telemetry_id";

        BindParameters(command, fuelTelemetry, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long fuelTelemetryId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM fuel_telemetry" +
            " WHERE fuel_telemetry_id = @fuel_telemetry_id";

        StaticUtilities.AddParameter(command, "@fuel_telemetry_id", fuelTelemetryId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, FuelTelemetry fuelTelemetry, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", fuelTelemetry.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@telemetry_timestamp", fuelTelemetry.TelemetryTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@fuel_level_liters", fuelTelemetry.FuelLevelLiters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@fuel_level_percent", fuelTelemetry.FuelLevelPercent, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@fuel_rate_liters_per_hour", fuelTelemetry.FuelRateLitersPerHour, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@instantaneous_fuel_economy_kmpl", fuelTelemetry.InstantaneousFuelEconomyKmpl, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@average_fuel_economy_kmpl", fuelTelemetry.AverageFuelEconomyKmpl, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@distance_to_empty_km", fuelTelemetry.DistanceToEmptyKm, DbType.Decimal);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@fuel_telemetry_id", fuelTelemetry.FuelTelemetryId, DbType.Int64);
        }
    }

    private static async Task<FuelTelemetry> MapRowAsync(DbDataReader dataReader) {
        FuelTelemetry fuelTelemetry = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<DateTime>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<decimal>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<decimal>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.GetFieldValueAsync<DateTime>(9)
        );
        return fuelTelemetry;
    }
}
