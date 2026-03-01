namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using VehicleDailyStatistic = Models.VehicleDailyStatistic;

public sealed class VehicleDailyStatisticRepository {
    private readonly DbDataSource dataSource;

    public VehicleDailyStatisticRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(VehicleDailyStatistic vehicleDailyStatistic) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO vehicle_daily_statistics" +
            " (vehicle_id, statistic_date, total_trips, total_distance_km," +
            " total_duration_minutes, total_idle_time_minutes, total_fuel_consumed_liters," +
            " total_energy_consumed_kwh, average_speed_kmh, max_speed_kmh," +
            " average_fuel_economy_kmpl, engine_runtime_hours, alert_count, dtc_count)" +
            " VALUES (@vehicle_id, @statistic_date, @total_trips, @total_distance_km," +
            " @total_duration_minutes, @total_idle_time_minutes, @total_fuel_consumed_liters," +
            " @total_energy_consumed_kwh, @average_speed_kmh, @max_speed_kmh," +
            " @average_fuel_economy_kmpl, @engine_runtime_hours, @alert_count, @dtc_count)" +
            " RETURNING statistic_id";

        BindParameters(command, vehicleDailyStatistic, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long statisticId = await dataReader.GetFieldValueAsync<long>(0);
        return statisticId;
    }

    public async Task<VehicleDailyStatistic?> FindByIdAsync(long statisticId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT statistic_id, vehicle_id, statistic_date, total_trips," +
            " total_distance_km, total_duration_minutes, total_idle_time_minutes," +
            " total_fuel_consumed_liters, total_energy_consumed_kwh, average_speed_kmh," +
            " max_speed_kmh, average_fuel_economy_kmpl, engine_runtime_hours," +
            " alert_count, dtc_count, created_at" +
            " FROM vehicle_daily_statistics" +
            " WHERE statistic_id = @statistic_id";

        StaticUtilities.AddParameter(command, "@statistic_id", statisticId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        VehicleDailyStatistic vehicleDailyStatistic = await MapRowAsync(dataReader);
        return vehicleDailyStatistic;
    }

    public async Task<List<VehicleDailyStatistic>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT statistic_id, vehicle_id, statistic_date, total_trips," +
            " total_distance_km, total_duration_minutes, total_idle_time_minutes," +
            " total_fuel_consumed_liters, total_energy_consumed_kwh, average_speed_kmh," +
            " max_speed_kmh, average_fuel_economy_kmpl, engine_runtime_hours," +
            " alert_count, dtc_count, created_at" +
            " FROM vehicle_daily_statistics" +
            " ORDER BY statistic_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<VehicleDailyStatistic> vehicleDailyStatistics = [];
        while (await dataReader.ReadAsync()) {
            VehicleDailyStatistic vehicleDailyStatistic = await MapRowAsync(dataReader);
            vehicleDailyStatistics.Add(vehicleDailyStatistic);
        }
        return vehicleDailyStatistics;
    }

    public async Task<bool> UpdateAsync(VehicleDailyStatistic vehicleDailyStatistic) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE vehicle_daily_statistics" +
            " SET vehicle_id = @vehicle_id," +
            " statistic_date = @statistic_date," +
            " total_trips = @total_trips," +
            " total_distance_km = @total_distance_km," +
            " total_duration_minutes = @total_duration_minutes," +
            " total_idle_time_minutes = @total_idle_time_minutes," +
            " total_fuel_consumed_liters = @total_fuel_consumed_liters," +
            " total_energy_consumed_kwh = @total_energy_consumed_kwh," +
            " average_speed_kmh = @average_speed_kmh," +
            " max_speed_kmh = @max_speed_kmh," +
            " average_fuel_economy_kmpl = @average_fuel_economy_kmpl," +
            " engine_runtime_hours = @engine_runtime_hours," +
            " alert_count = @alert_count," +
            " dtc_count = @dtc_count" +
            " WHERE statistic_id = @statistic_id";

        BindParameters(command, vehicleDailyStatistic, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long statisticId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM vehicle_daily_statistics" +
            " WHERE statistic_id = @statistic_id";

        StaticUtilities.AddParameter(command, "@statistic_id", statisticId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, VehicleDailyStatistic vehicleDailyStatistic, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", vehicleDailyStatistic.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@statistic_date", vehicleDailyStatistic.StatisticDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@total_trips", vehicleDailyStatistic.TotalTrips, DbType.Int32);
        StaticUtilities.AddParameter(command, "@total_distance_km", vehicleDailyStatistic.TotalDistanceKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_duration_minutes", vehicleDailyStatistic.TotalDurationMinutes, DbType.Int32);
        StaticUtilities.AddParameter(command, "@total_idle_time_minutes", vehicleDailyStatistic.TotalIdleTimeMinutes, DbType.Int32);
        StaticUtilities.AddParameter(command, "@total_fuel_consumed_liters", vehicleDailyStatistic.TotalFuelConsumedLiters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_energy_consumed_kwh", vehicleDailyStatistic.TotalEnergyConsumedKwh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@average_speed_kmh", vehicleDailyStatistic.AverageSpeedKmh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@max_speed_kmh", vehicleDailyStatistic.MaxSpeedKmh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@average_fuel_economy_kmpl", vehicleDailyStatistic.AverageFuelEconomyKmpl, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@engine_runtime_hours", vehicleDailyStatistic.EngineRuntimeHours, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@alert_count", vehicleDailyStatistic.AlertCount, DbType.Int32);
        StaticUtilities.AddParameter(command, "@dtc_count", vehicleDailyStatistic.DtcCount, DbType.Int32);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@statistic_id", vehicleDailyStatistic.StatisticId, DbType.Int64);
        }
    }

    private static async Task<VehicleDailyStatistic> MapRowAsync(DbDataReader dataReader) {
        VehicleDailyStatistic vehicleDailyStatistic = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<DateOnly>(2),
            await dataReader.GetFieldValueAsync<int>(3),
            await dataReader.GetFieldValueAsync<decimal>(4),
            await dataReader.GetFieldValueAsync<int>(5),
            await dataReader.GetFieldValueAsync<int>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<decimal>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<decimal>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<decimal>(12),
            await dataReader.GetFieldValueAsync<int>(13),
            await dataReader.GetFieldValueAsync<int>(14),
            await dataReader.GetFieldValueAsync<DateTime>(15)
        );
        return vehicleDailyStatistic;
    }
}
