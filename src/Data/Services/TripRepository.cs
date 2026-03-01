namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using Trip = Models.Trip;

public sealed class TripRepository {
    private readonly DbDataSource dataSource;

    public TripRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(Trip trip) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO trips" +
            " (vehicle_id, driver_id, trip_start_timestamp, trip_end_timestamp," +
            " start_latitude, start_longitude, end_latitude, end_longitude," +
            " start_odometer_km, end_odometer_km, total_distance_km," +
            " total_duration_minutes, average_speed_kmh, max_speed_kmh," +
            " idle_time_minutes, fuel_consumed_liters, energy_consumed_kwh," +
            " trip_purpose, trip_status)" +
            " VALUES (@vehicle_id, @driver_id, @trip_start_timestamp, @trip_end_timestamp," +
            " @start_latitude, @start_longitude, @end_latitude, @end_longitude," +
            " @start_odometer_km, @end_odometer_km, @total_distance_km," +
            " @total_duration_minutes, @average_speed_kmh, @max_speed_kmh," +
            " @idle_time_minutes, @fuel_consumed_liters, @energy_consumed_kwh," +
            " @trip_purpose, @trip_status)" +
            " RETURNING trip_id";

        BindParameters(command, trip, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long tripId = await dataReader.GetFieldValueAsync<long>(0);
        return tripId;
    }

    public async Task<Trip?> FindByIdAsync(long tripId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT trip_id, vehicle_id, driver_id, trip_start_timestamp," +
            " trip_end_timestamp, start_latitude, start_longitude, end_latitude," +
            " end_longitude, start_odometer_km, end_odometer_km, total_distance_km," +
            " total_duration_minutes, average_speed_kmh, max_speed_kmh," +
            " idle_time_minutes, fuel_consumed_liters, energy_consumed_kwh," +
            " trip_purpose, trip_status, created_at, updated_at" +
            " FROM trips" +
            " WHERE trip_id = @trip_id";

        StaticUtilities.AddParameter(command, "@trip_id", tripId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        Trip trip = await MapRowAsync(dataReader);
        return trip;
    }

    public async Task<List<Trip>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT trip_id, vehicle_id, driver_id, trip_start_timestamp," +
            " trip_end_timestamp, start_latitude, start_longitude, end_latitude," +
            " end_longitude, start_odometer_km, end_odometer_km, total_distance_km," +
            " total_duration_minutes, average_speed_kmh, max_speed_kmh," +
            " idle_time_minutes, fuel_consumed_liters, energy_consumed_kwh," +
            " trip_purpose, trip_status, created_at, updated_at" +
            " FROM trips" +
            " ORDER BY trip_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<Trip> trips = [];
        while (await dataReader.ReadAsync()) {
            Trip trip = await MapRowAsync(dataReader);
            trips.Add(trip);
        }
        return trips;
    }

    public async Task<bool> UpdateAsync(Trip trip) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE trips" +
            " SET vehicle_id = @vehicle_id," +
            " driver_id = @driver_id," +
            " trip_start_timestamp = @trip_start_timestamp," +
            " trip_end_timestamp = @trip_end_timestamp," +
            " start_latitude = @start_latitude," +
            " start_longitude = @start_longitude," +
            " end_latitude = @end_latitude," +
            " end_longitude = @end_longitude," +
            " start_odometer_km = @start_odometer_km," +
            " end_odometer_km = @end_odometer_km," +
            " total_distance_km = @total_distance_km," +
            " total_duration_minutes = @total_duration_minutes," +
            " average_speed_kmh = @average_speed_kmh," +
            " max_speed_kmh = @max_speed_kmh," +
            " idle_time_minutes = @idle_time_minutes," +
            " fuel_consumed_liters = @fuel_consumed_liters," +
            " energy_consumed_kwh = @energy_consumed_kwh," +
            " trip_purpose = @trip_purpose," +
            " trip_status = @trip_status," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE trip_id = @trip_id";

        BindParameters(command, trip, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long tripId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM trips" +
            " WHERE trip_id = @trip_id";

        StaticUtilities.AddParameter(command, "@trip_id", tripId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, Trip trip, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", trip.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@driver_id", trip.DriverId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@trip_start_timestamp", trip.TripStartTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@trip_end_timestamp", trip.TripEndTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@start_latitude", trip.StartLatitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@start_longitude", trip.StartLongitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@end_latitude", trip.EndLatitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@end_longitude", trip.EndLongitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@start_odometer_km", trip.StartOdometerKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@end_odometer_km", trip.EndOdometerKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_distance_km", trip.TotalDistanceKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_duration_minutes", trip.TotalDurationMinutes, DbType.Int32);
        StaticUtilities.AddParameter(command, "@average_speed_kmh", trip.AverageSpeedKmh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@max_speed_kmh", trip.MaxSpeedKmh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@idle_time_minutes", trip.IdleTimeMinutes, DbType.Int32);
        StaticUtilities.AddParameter(command, "@fuel_consumed_liters", trip.FuelConsumedLiters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@energy_consumed_kwh", trip.EnergyConsumedKwh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@trip_purpose", trip.TripPurpose, DbType.String);
        StaticUtilities.AddParameter(command, "@trip_status", trip.TripStatus, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@trip_id", trip.TripId, DbType.Int64);
        }
    }

    private static async Task<Trip> MapRowAsync(DbDataReader dataReader) {
        Trip trip = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.IsDBNullAsync(2) ? null : await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.GetFieldValueAsync<DateTime>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<DateTime>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<decimal>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<decimal>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<int>(12),
            await dataReader.IsDBNullAsync(13) ? null : await dataReader.GetFieldValueAsync<decimal>(13),
            await dataReader.IsDBNullAsync(14) ? null : await dataReader.GetFieldValueAsync<decimal>(14),
            await dataReader.IsDBNullAsync(15) ? null : await dataReader.GetFieldValueAsync<int>(15),
            await dataReader.IsDBNullAsync(16) ? null : await dataReader.GetFieldValueAsync<decimal>(16),
            await dataReader.IsDBNullAsync(17) ? null : await dataReader.GetFieldValueAsync<decimal>(17),
            await dataReader.IsDBNullAsync(18) ? null : await dataReader.GetFieldValueAsync<string>(18),
            await dataReader.GetFieldValueAsync<string>(19),
            await dataReader.GetFieldValueAsync<DateTime>(20),
            await dataReader.GetFieldValueAsync<DateTime>(21)
        );
        return trip;
    }
}
