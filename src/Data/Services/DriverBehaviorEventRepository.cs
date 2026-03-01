namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using DriverBehaviorEvent = Models.DriverBehaviorEvent;

public sealed class DriverBehaviorEventRepository {
    private readonly DbDataSource dataSource;

    public DriverBehaviorEventRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(DriverBehaviorEvent driverBehaviorEvent) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO driver_behavior_events" +
            " (trip_id, driver_id, event_timestamp, event_type," +
            " severity_level, latitude, longitude, speed_kmh," +
            " acceleration_g, event_duration_seconds, event_details)" +
            " VALUES (@trip_id, @driver_id, @event_timestamp, @event_type," +
            " @severity_level, @latitude, @longitude, @speed_kmh," +
            " @acceleration_g, @event_duration_seconds, @event_details)" +
            " RETURNING behavior_event_id";

        BindParameters(command, driverBehaviorEvent, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long behaviorEventId = await dataReader.GetFieldValueAsync<long>(0);
        return behaviorEventId;
    }

    public async Task<DriverBehaviorEvent?> FindByIdAsync(long behaviorEventId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT behavior_event_id, trip_id, driver_id, event_timestamp," +
            " event_type, severity_level, latitude, longitude," +
            " speed_kmh, acceleration_g, event_duration_seconds, event_details, created_at" +
            " FROM driver_behavior_events" +
            " WHERE behavior_event_id = @behavior_event_id";

        StaticUtilities.AddParameter(command, "@behavior_event_id", behaviorEventId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        DriverBehaviorEvent driverBehaviorEvent = await MapRowAsync(dataReader);
        return driverBehaviorEvent;
    }

    public async Task<List<DriverBehaviorEvent>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT behavior_event_id, trip_id, driver_id, event_timestamp," +
            " event_type, severity_level, latitude, longitude," +
            " speed_kmh, acceleration_g, event_duration_seconds, event_details, created_at" +
            " FROM driver_behavior_events" +
            " ORDER BY behavior_event_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<DriverBehaviorEvent> driverBehaviorEvents = [];
        while (await dataReader.ReadAsync()) {
            DriverBehaviorEvent driverBehaviorEvent = await MapRowAsync(dataReader);
            driverBehaviorEvents.Add(driverBehaviorEvent);
        }
        return driverBehaviorEvents;
    }

    public async Task<bool> UpdateAsync(DriverBehaviorEvent driverBehaviorEvent) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE driver_behavior_events" +
            " SET trip_id = @trip_id," +
            " driver_id = @driver_id," +
            " event_timestamp = @event_timestamp," +
            " event_type = @event_type," +
            " severity_level = @severity_level," +
            " latitude = @latitude," +
            " longitude = @longitude," +
            " speed_kmh = @speed_kmh," +
            " acceleration_g = @acceleration_g," +
            " event_duration_seconds = @event_duration_seconds," +
            " event_details = @event_details" +
            " WHERE behavior_event_id = @behavior_event_id";

        BindParameters(command, driverBehaviorEvent, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long behaviorEventId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM driver_behavior_events" +
            " WHERE behavior_event_id = @behavior_event_id";

        StaticUtilities.AddParameter(command, "@behavior_event_id", behaviorEventId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, DriverBehaviorEvent driverBehaviorEvent, bool includeId) {
        StaticUtilities.AddParameter(command, "@trip_id", driverBehaviorEvent.TripId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@driver_id", driverBehaviorEvent.DriverId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@event_timestamp", driverBehaviorEvent.EventTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@event_type", driverBehaviorEvent.EventType, DbType.String);
        StaticUtilities.AddParameter(command, "@severity_level", driverBehaviorEvent.SeverityLevel, DbType.String);
        StaticUtilities.AddParameter(command, "@latitude", driverBehaviorEvent.Latitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@longitude", driverBehaviorEvent.Longitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@speed_kmh", driverBehaviorEvent.SpeedKmh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@acceleration_g", driverBehaviorEvent.AccelerationG, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@event_duration_seconds", driverBehaviorEvent.EventDurationSeconds, DbType.Int32);
        StaticUtilities.AddParameter(command, "@event_details", driverBehaviorEvent.EventDetails, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@behavior_event_id", driverBehaviorEvent.BehaviorEventId, DbType.Int64);
        }
    }

    private static async Task<DriverBehaviorEvent> MapRowAsync(DbDataReader dataReader) {
        DriverBehaviorEvent driverBehaviorEvent = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.GetFieldValueAsync<DateTime>(3),
            await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<decimal>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<int>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<string>(11),
            await dataReader.GetFieldValueAsync<DateTime>(12)
        );
        return driverBehaviorEvent;
    }
}
