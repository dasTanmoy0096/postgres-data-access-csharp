namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using TripWaypoint = Models.TripWaypoint;

public sealed class TripWaypointRepository {
    private readonly DbDataSource dataSource;

    public TripWaypointRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(TripWaypoint tripWaypoint) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO trip_waypoints" +
            " (trip_id, waypoint_timestamp, waypoint_sequence," +
            " latitude, longitude, speed_kmh, heading_degrees, odometer_km)" +
            " VALUES (@trip_id, @waypoint_timestamp, @waypoint_sequence," +
            " @latitude, @longitude, @speed_kmh, @heading_degrees, @odometer_km)" +
            " RETURNING waypoint_id";

        BindParameters(command, tripWaypoint, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long waypointId = await dataReader.GetFieldValueAsync<long>(0);
        return waypointId;
    }

    public async Task<TripWaypoint?> FindByIdAsync(long waypointId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT waypoint_id, trip_id, waypoint_timestamp, waypoint_sequence," +
            " latitude, longitude, speed_kmh, heading_degrees, odometer_km, created_at" +
            " FROM trip_waypoints" +
            " WHERE waypoint_id = @waypoint_id";

        StaticUtilities.AddParameter(command, "@waypoint_id", waypointId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        TripWaypoint tripWaypoint = await MapRowAsync(dataReader);
        return tripWaypoint;
    }

    public async Task<List<TripWaypoint>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT waypoint_id, trip_id, waypoint_timestamp, waypoint_sequence," +
            " latitude, longitude, speed_kmh, heading_degrees, odometer_km, created_at" +
            " FROM trip_waypoints" +
            " ORDER BY waypoint_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<TripWaypoint> tripWaypoints = [];
        while (await dataReader.ReadAsync()) {
            TripWaypoint tripWaypoint = await MapRowAsync(dataReader);
            tripWaypoints.Add(tripWaypoint);
        }
        return tripWaypoints;
    }

    public async Task<bool> UpdateAsync(TripWaypoint tripWaypoint) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE trip_waypoints" +
            " SET trip_id = @trip_id," +
            " waypoint_timestamp = @waypoint_timestamp," +
            " waypoint_sequence = @waypoint_sequence," +
            " latitude = @latitude," +
            " longitude = @longitude," +
            " speed_kmh = @speed_kmh," +
            " heading_degrees = @heading_degrees," +
            " odometer_km = @odometer_km" +
            " WHERE waypoint_id = @waypoint_id";

        BindParameters(command, tripWaypoint, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long waypointId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM trip_waypoints" +
            " WHERE waypoint_id = @waypoint_id";

        StaticUtilities.AddParameter(command, "@waypoint_id", waypointId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, TripWaypoint tripWaypoint, bool includeId) {
        StaticUtilities.AddParameter(command, "@trip_id", tripWaypoint.TripId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@waypoint_timestamp", tripWaypoint.WaypointTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@waypoint_sequence", tripWaypoint.WaypointSequence, DbType.Int32);
        StaticUtilities.AddParameter(command, "@latitude", tripWaypoint.Latitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@longitude", tripWaypoint.Longitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@speed_kmh", tripWaypoint.SpeedKmh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@heading_degrees", tripWaypoint.HeadingDegrees, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@odometer_km", tripWaypoint.OdometerKm, DbType.Decimal);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@waypoint_id", tripWaypoint.WaypointId, DbType.Int64);
        }
    }

    private static async Task<TripWaypoint> MapRowAsync(DbDataReader dataReader) {
        TripWaypoint tripWaypoint = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<DateTime>(2),
            await dataReader.GetFieldValueAsync<int>(3),
            await dataReader.GetFieldValueAsync<decimal>(4),
            await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.GetFieldValueAsync<DateTime>(9)
        );
        return tripWaypoint;
    }
}
