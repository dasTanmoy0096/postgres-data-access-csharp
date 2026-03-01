namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using TelemetryReading = Models.TelemetryReading;

public sealed class TelemetryReadingRepository {
    private readonly DbDataSource dataSource;

    public TelemetryReadingRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(TelemetryReading telemetryReading) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO telemetry_readings" +
            " (vehicle_sensor_id, reading_timestamp, reading_value," +
            " reading_quality_score, is_anomaly, anomaly_reason)" +
            " VALUES (@vehicle_sensor_id, @reading_timestamp, @reading_value," +
            " @reading_quality_score, @is_anomaly, @anomaly_reason)" +
            " RETURNING telemetry_reading_id";

        BindParameters(command, telemetryReading, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long telemetryReadingId = await dataReader.GetFieldValueAsync<long>(0);
        return telemetryReadingId;
    }

    public async Task<TelemetryReading?> FindByIdAsync(long telemetryReadingId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT telemetry_reading_id, vehicle_sensor_id, reading_timestamp," +
            " reading_value, reading_quality_score, is_anomaly, anomaly_reason, created_at" +
            " FROM telemetry_readings" +
            " WHERE telemetry_reading_id = @telemetry_reading_id";

        StaticUtilities.AddParameter(command, "@telemetry_reading_id", telemetryReadingId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        TelemetryReading telemetryReading = await MapRowAsync(dataReader);
        return telemetryReading;
    }

    public async Task<List<TelemetryReading>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT telemetry_reading_id, vehicle_sensor_id, reading_timestamp," +
            " reading_value, reading_quality_score, is_anomaly, anomaly_reason, created_at" +
            " FROM telemetry_readings" +
            " ORDER BY telemetry_reading_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<TelemetryReading> telemetryReadings = [];
        while (await dataReader.ReadAsync()) {
            TelemetryReading telemetryReading = await MapRowAsync(dataReader);
            telemetryReadings.Add(telemetryReading);
        }
        return telemetryReadings;
    }

    public async Task<bool> UpdateAsync(TelemetryReading telemetryReading) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE telemetry_readings" +
            " SET vehicle_sensor_id = @vehicle_sensor_id," +
            " reading_timestamp = @reading_timestamp," +
            " reading_value = @reading_value," +
            " reading_quality_score = @reading_quality_score," +
            " is_anomaly = @is_anomaly," +
            " anomaly_reason = @anomaly_reason" +
            " WHERE telemetry_reading_id = @telemetry_reading_id";

        BindParameters(command, telemetryReading, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long telemetryReadingId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM telemetry_readings" +
            " WHERE telemetry_reading_id = @telemetry_reading_id";

        StaticUtilities.AddParameter(command, "@telemetry_reading_id", telemetryReadingId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, TelemetryReading telemetryReading, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_sensor_id", telemetryReading.VehicleSensorId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@reading_timestamp", telemetryReading.ReadingTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@reading_value", telemetryReading.ReadingValue, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@reading_quality_score", telemetryReading.ReadingQualityScore, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@is_anomaly", telemetryReading.IsAnomaly, DbType.Boolean);
        StaticUtilities.AddParameter(command, "@anomaly_reason", telemetryReading.AnomalyReason, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@telemetry_reading_id", telemetryReading.TelemetryReadingId, DbType.Int64);
        }
    }

    private static async Task<TelemetryReading> MapRowAsync(DbDataReader dataReader) {
        TelemetryReading telemetryReading = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<DateTime>(2),
            await dataReader.GetFieldValueAsync<decimal>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<decimal>(4),
            await dataReader.GetFieldValueAsync<bool>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.GetFieldValueAsync<DateTime>(7)
        );
        return telemetryReading;
    }
}
