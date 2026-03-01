namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using GeofenceEvent = Models.GeofenceEvent;

public sealed class GeofenceEventRepository {
    private readonly DbDataSource dataSource;

    public GeofenceEventRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(GeofenceEvent geofenceEvent) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO geofence_events" +
            " (vehicle_id, geofence_id, event_type, event_timestamp," +
            " latitude, longitude, speed_kmh)" +
            " VALUES (@vehicle_id, @geofence_id, @event_type, @event_timestamp," +
            " @latitude, @longitude, @speed_kmh)" +
            " RETURNING geofence_event_id";

        BindParameters(command, geofenceEvent, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long geofenceEventId = await dataReader.GetFieldValueAsync<long>(0);
        return geofenceEventId;
    }

    public async Task<GeofenceEvent?> FindByIdAsync(long geofenceEventId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT geofence_event_id, vehicle_id, geofence_id, event_type," +
            " event_timestamp, latitude, longitude, speed_kmh, created_at" +
            " FROM geofence_events" +
            " WHERE geofence_event_id = @geofence_event_id";

        StaticUtilities.AddParameter(command, "@geofence_event_id", geofenceEventId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        GeofenceEvent geofenceEvent = await MapRowAsync(dataReader);
        return geofenceEvent;
    }

    public async Task<List<GeofenceEvent>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT geofence_event_id, vehicle_id, geofence_id, event_type," +
            " event_timestamp, latitude, longitude, speed_kmh, created_at" +
            " FROM geofence_events" +
            " ORDER BY geofence_event_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<GeofenceEvent> geofenceEvents = [];
        while (await dataReader.ReadAsync()) {
            GeofenceEvent geofenceEvent = await MapRowAsync(dataReader);
            geofenceEvents.Add(geofenceEvent);
        }
        return geofenceEvents;
    }

    public async Task<bool> UpdateAsync(GeofenceEvent geofenceEvent) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE geofence_events" +
            " SET vehicle_id = @vehicle_id," +
            " geofence_id = @geofence_id," +
            " event_type = @event_type," +
            " event_timestamp = @event_timestamp," +
            " latitude = @latitude," +
            " longitude = @longitude," +
            " speed_kmh = @speed_kmh" +
            " WHERE geofence_event_id = @geofence_event_id";

        BindParameters(command, geofenceEvent, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long geofenceEventId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM geofence_events" +
            " WHERE geofence_event_id = @geofence_event_id";

        StaticUtilities.AddParameter(command, "@geofence_event_id", geofenceEventId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, GeofenceEvent geofenceEvent, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", geofenceEvent.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@geofence_id", geofenceEvent.GeofenceId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@event_type", geofenceEvent.EventType, DbType.String);
        StaticUtilities.AddParameter(command, "@event_timestamp", geofenceEvent.EventTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@latitude", geofenceEvent.Latitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@longitude", geofenceEvent.Longitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@speed_kmh", geofenceEvent.SpeedKmh, DbType.Decimal);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@geofence_event_id", geofenceEvent.GeofenceEventId, DbType.Int64);
        }
    }

    private static async Task<GeofenceEvent> MapRowAsync(DbDataReader dataReader) {
        GeofenceEvent geofenceEvent = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.GetFieldValueAsync<DateTime>(4),
            await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.GetFieldValueAsync<DateTime>(8)
        );
        return geofenceEvent;
    }
}
