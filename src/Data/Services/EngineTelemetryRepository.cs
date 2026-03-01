namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using EngineTelemetry = Models.EngineTelemetry;

public sealed class EngineTelemetryRepository {
    private readonly DbDataSource dataSource;

    public EngineTelemetryRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(EngineTelemetry engineTelemetry) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO engine_telemetry" +
            " (vehicle_id, telemetry_timestamp, engine_rpm, engine_load_percent," +
            " coolant_temperature_celsius, oil_pressure_kpa, oil_temperature_celsius," +
            " intake_air_temperature_celsius, throttle_position_percent," +
            " fuel_pressure_kpa, engine_runtime_hours)" +
            " VALUES (@vehicle_id, @telemetry_timestamp, @engine_rpm, @engine_load_percent," +
            " @coolant_temperature_celsius, @oil_pressure_kpa, @oil_temperature_celsius," +
            " @intake_air_temperature_celsius, @throttle_position_percent," +
            " @fuel_pressure_kpa, @engine_runtime_hours)" +
            " RETURNING engine_telemetry_id";

        BindParameters(command, engineTelemetry, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long engineTelemetryId = await dataReader.GetFieldValueAsync<long>(0);
        return engineTelemetryId;
    }

    public async Task<EngineTelemetry?> FindByIdAsync(long engineTelemetryId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT engine_telemetry_id, vehicle_id, telemetry_timestamp, engine_rpm," +
            " engine_load_percent, coolant_temperature_celsius, oil_pressure_kpa," +
            " oil_temperature_celsius, intake_air_temperature_celsius," +
            " throttle_position_percent, fuel_pressure_kpa, engine_runtime_hours, created_at" +
            " FROM engine_telemetry" +
            " WHERE engine_telemetry_id = @engine_telemetry_id";

        StaticUtilities.AddParameter(command, "@engine_telemetry_id", engineTelemetryId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        EngineTelemetry engineTelemetry = await MapRowAsync(dataReader);
        return engineTelemetry;
    }

    public async Task<List<EngineTelemetry>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT engine_telemetry_id, vehicle_id, telemetry_timestamp, engine_rpm," +
            " engine_load_percent, coolant_temperature_celsius, oil_pressure_kpa," +
            " oil_temperature_celsius, intake_air_temperature_celsius," +
            " throttle_position_percent, fuel_pressure_kpa, engine_runtime_hours, created_at" +
            " FROM engine_telemetry" +
            " ORDER BY engine_telemetry_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<EngineTelemetry> engineTelemetries = [];
        while (await dataReader.ReadAsync()) {
            EngineTelemetry engineTelemetry = await MapRowAsync(dataReader);
            engineTelemetries.Add(engineTelemetry);
        }
        return engineTelemetries;
    }

    public async Task<bool> UpdateAsync(EngineTelemetry engineTelemetry) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE engine_telemetry" +
            " SET vehicle_id = @vehicle_id," +
            " telemetry_timestamp = @telemetry_timestamp," +
            " engine_rpm = @engine_rpm," +
            " engine_load_percent = @engine_load_percent," +
            " coolant_temperature_celsius = @coolant_temperature_celsius," +
            " oil_pressure_kpa = @oil_pressure_kpa," +
            " oil_temperature_celsius = @oil_temperature_celsius," +
            " intake_air_temperature_celsius = @intake_air_temperature_celsius," +
            " throttle_position_percent = @throttle_position_percent," +
            " fuel_pressure_kpa = @fuel_pressure_kpa," +
            " engine_runtime_hours = @engine_runtime_hours" +
            " WHERE engine_telemetry_id = @engine_telemetry_id";

        BindParameters(command, engineTelemetry, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long engineTelemetryId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM engine_telemetry" +
            " WHERE engine_telemetry_id = @engine_telemetry_id";

        StaticUtilities.AddParameter(command, "@engine_telemetry_id", engineTelemetryId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, EngineTelemetry engineTelemetry, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", engineTelemetry.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@telemetry_timestamp", engineTelemetry.TelemetryTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@engine_rpm", engineTelemetry.EngineRpm, DbType.Int32);
        StaticUtilities.AddParameter(command, "@engine_load_percent", engineTelemetry.EngineLoadPercent, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@coolant_temperature_celsius", engineTelemetry.CoolantTemperatureCelsius, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@oil_pressure_kpa", engineTelemetry.OilPressureKpa, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@oil_temperature_celsius", engineTelemetry.OilTemperatureCelsius, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@intake_air_temperature_celsius", engineTelemetry.IntakeAirTemperatureCelsius, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@throttle_position_percent", engineTelemetry.ThrottlePositionPercent, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@fuel_pressure_kpa", engineTelemetry.FuelPressureKpa, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@engine_runtime_hours", engineTelemetry.EngineRuntimeHours, DbType.Decimal);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@engine_telemetry_id", engineTelemetry.EngineTelemetryId, DbType.Int64);
        }
    }

    private static async Task<EngineTelemetry> MapRowAsync(DbDataReader dataReader) {
        EngineTelemetry engineTelemetry = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<DateTime>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<int>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<decimal>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<decimal>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<decimal>(11),
            await dataReader.GetFieldValueAsync<DateTime>(12)
        );
        return engineTelemetry;
    }
}
