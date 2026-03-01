namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using GpsTelemetry = Models.GpsTelemetry;

public sealed class GpsTelemetryRepository {
    private readonly DbDataSource dataSource;

    public GpsTelemetryRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(GpsTelemetry gpsTelemetry) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO gps_telemetry" +
            " (vehicle_id, gps_timestamp, latitude, longitude, altitude_meters," +
            " speed_kmh, heading_degrees, gps_accuracy_meters, satellite_count," +
            " odometer_km)" +
            " VALUES (@vehicle_id, @gps_timestamp, @latitude, @longitude, @altitude_meters," +
            " @speed_kmh, @heading_degrees, @gps_accuracy_meters, @satellite_count," +
            " @odometer_km)" +
            " RETURNING gps_telemetry_id";

        BindParameters(command, gpsTelemetry, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long gpsTelemetryId = await dataReader.GetFieldValueAsync<long>(0);
        return gpsTelemetryId;
    }

    public async Task<GpsTelemetry?> FindByIdAsync(long gpsTelemetryId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT gps_telemetry_id, vehicle_id, gps_timestamp, latitude, longitude," +
            " altitude_meters, speed_kmh, heading_degrees, gps_accuracy_meters," +
            " satellite_count, odometer_km, created_at" +
            " FROM gps_telemetry" +
            " WHERE gps_telemetry_id = @gps_telemetry_id";

        StaticUtilities.AddParameter(command, "@gps_telemetry_id", gpsTelemetryId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        GpsTelemetry gpsTelemetry = await MapRowAsync(dataReader);
        return gpsTelemetry;
    }

    public async Task<List<GpsTelemetry>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT gps_telemetry_id, vehicle_id, gps_timestamp, latitude, longitude," +
            " altitude_meters, speed_kmh, heading_degrees, gps_accuracy_meters," +
            " satellite_count, odometer_km, created_at" +
            " FROM gps_telemetry" +
            " ORDER BY gps_telemetry_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<GpsTelemetry> gpsTelemetries = [];
        while (await dataReader.ReadAsync()) {
            GpsTelemetry gpsTelemetry = await MapRowAsync(dataReader);
            gpsTelemetries.Add(gpsTelemetry);
        }
        return gpsTelemetries;
    }

    public async Task<bool> UpdateAsync(GpsTelemetry gpsTelemetry) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE gps_telemetry" +
            " SET vehicle_id = @vehicle_id," +
            " gps_timestamp = @gps_timestamp," +
            " latitude = @latitude," +
            " longitude = @longitude," +
            " altitude_meters = @altitude_meters," +
            " speed_kmh = @speed_kmh," +
            " heading_degrees = @heading_degrees," +
            " gps_accuracy_meters = @gps_accuracy_meters," +
            " satellite_count = @satellite_count," +
            " odometer_km = @odometer_km" +
            " WHERE gps_telemetry_id = @gps_telemetry_id";

        BindParameters(command, gpsTelemetry, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long gpsTelemetryId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM gps_telemetry" +
            " WHERE gps_telemetry_id = @gps_telemetry_id";

        StaticUtilities.AddParameter(command, "@gps_telemetry_id", gpsTelemetryId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, GpsTelemetry gpsTelemetry, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", gpsTelemetry.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@gps_timestamp", gpsTelemetry.GpsTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@latitude", gpsTelemetry.Latitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@longitude", gpsTelemetry.Longitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@altitude_meters", gpsTelemetry.AltitudeMeters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@speed_kmh", gpsTelemetry.SpeedKmh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@heading_degrees", gpsTelemetry.HeadingDegrees, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@gps_accuracy_meters", gpsTelemetry.GpsAccuracyMeters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@satellite_count", gpsTelemetry.SatelliteCount, DbType.Int32);
        StaticUtilities.AddParameter(command, "@odometer_km", gpsTelemetry.OdometerKm, DbType.Decimal);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@gps_telemetry_id", gpsTelemetry.GpsTelemetryId, DbType.Int64);
        }
    }

    private static async Task<GpsTelemetry> MapRowAsync(DbDataReader dataReader) {
        GpsTelemetry gpsTelemetry = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<DateTime>(2),
            await dataReader.GetFieldValueAsync<decimal>(3),
            await dataReader.GetFieldValueAsync<decimal>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<int>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.GetFieldValueAsync<DateTime>(11)
        );
        return gpsTelemetry;
    }
}
