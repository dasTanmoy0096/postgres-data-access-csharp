namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using BatteryTelemetry = Models.BatteryTelemetry;
using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;

public sealed class BatteryTelemetryRepository {
    private readonly DbDataSource dataSource;

    public BatteryTelemetryRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(BatteryTelemetry batteryTelemetry) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO battery_telemetry" +
            " (vehicle_id, telemetry_timestamp, battery_charge_percent," +
            " battery_voltage_volts, battery_current_amps, battery_temperature_celsius," +
            " battery_health_percent, range_remaining_km, charging_status," +
            " estimated_time_to_full_charge_minutes)" +
            " VALUES (@vehicle_id, @telemetry_timestamp, @battery_charge_percent," +
            " @battery_voltage_volts, @battery_current_amps, @battery_temperature_celsius," +
            " @battery_health_percent, @range_remaining_km, @charging_status," +
            " @estimated_time_to_full_charge_minutes)" +
            " RETURNING battery_telemetry_id";

        BindParameters(command, batteryTelemetry, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long batteryTelemetryId = await dataReader.GetFieldValueAsync<long>(0);
        return batteryTelemetryId;
    }

    public async Task<BatteryTelemetry?> FindByIdAsync(long batteryTelemetryId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT battery_telemetry_id, vehicle_id, telemetry_timestamp," +
            " battery_charge_percent, battery_voltage_volts, battery_current_amps," +
            " battery_temperature_celsius, battery_health_percent, range_remaining_km," +
            " charging_status, estimated_time_to_full_charge_minutes, created_at" +
            " FROM battery_telemetry" +
            " WHERE battery_telemetry_id = @battery_telemetry_id";

        StaticUtilities.AddParameter(command, "@battery_telemetry_id", batteryTelemetryId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        BatteryTelemetry batteryTelemetry = await MapRowAsync(dataReader);
        return batteryTelemetry;
    }

    public async Task<List<BatteryTelemetry>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT battery_telemetry_id, vehicle_id, telemetry_timestamp," +
            " battery_charge_percent, battery_voltage_volts, battery_current_amps," +
            " battery_temperature_celsius, battery_health_percent, range_remaining_km," +
            " charging_status, estimated_time_to_full_charge_minutes, created_at" +
            " FROM battery_telemetry" +
            " ORDER BY battery_telemetry_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<BatteryTelemetry> batteryTelemetries = [];
        while (await dataReader.ReadAsync()) {
            BatteryTelemetry batteryTelemetry = await MapRowAsync(dataReader);
            batteryTelemetries.Add(batteryTelemetry);
        }
        return batteryTelemetries;
    }

    public async Task<bool> UpdateAsync(BatteryTelemetry batteryTelemetry) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE battery_telemetry" +
            " SET vehicle_id = @vehicle_id," +
            " telemetry_timestamp = @telemetry_timestamp," +
            " battery_charge_percent = @battery_charge_percent," +
            " battery_voltage_volts = @battery_voltage_volts," +
            " battery_current_amps = @battery_current_amps," +
            " battery_temperature_celsius = @battery_temperature_celsius," +
            " battery_health_percent = @battery_health_percent," +
            " range_remaining_km = @range_remaining_km," +
            " charging_status = @charging_status," +
            " estimated_time_to_full_charge_minutes = @estimated_time_to_full_charge_minutes" +
            " WHERE battery_telemetry_id = @battery_telemetry_id";

        BindParameters(command, batteryTelemetry, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long batteryTelemetryId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM battery_telemetry" +
            " WHERE battery_telemetry_id = @battery_telemetry_id";

        StaticUtilities.AddParameter(command, "@battery_telemetry_id", batteryTelemetryId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, BatteryTelemetry batteryTelemetry, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", batteryTelemetry.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@telemetry_timestamp", batteryTelemetry.TelemetryTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@battery_charge_percent", batteryTelemetry.BatteryChargePercent, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@battery_voltage_volts", batteryTelemetry.BatteryVoltageVolts, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@battery_current_amps", batteryTelemetry.BatteryCurrentAmps, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@battery_temperature_celsius", batteryTelemetry.BatteryTemperatureCelsius, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@battery_health_percent", batteryTelemetry.BatteryHealthPercent, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@range_remaining_km", batteryTelemetry.RangeRemainingKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@charging_status", batteryTelemetry.ChargingStatus, DbType.String);
        StaticUtilities.AddParameter(command, "@estimated_time_to_full_charge_minutes", batteryTelemetry.EstimatedTimeToFullChargeMinutes, DbType.Int32);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@battery_telemetry_id", batteryTelemetry.BatteryTelemetryId, DbType.Int64);
        }
    }

    private static async Task<BatteryTelemetry> MapRowAsync(DbDataReader dataReader) {
        BatteryTelemetry batteryTelemetry = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<DateTime>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<decimal>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<decimal>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<string>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<int>(10),
            await dataReader.GetFieldValueAsync<DateTime>(11)
        );
        return batteryTelemetry;
    }
}
