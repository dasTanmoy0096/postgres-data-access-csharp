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
using FleetDailyStatistic = Models.FleetDailyStatistic;

public sealed class FleetDailyStatisticRepository {
    private readonly DbDataSource dataSource;

    public FleetDailyStatisticRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(FleetDailyStatistic fleetDailyStatistic) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO fleet_daily_statistics" +
            " (fleet_id, statistic_date, active_vehicle_count, total_trips," +
            " total_distance_km, total_duration_hours, total_fuel_consumed_liters," +
            " total_energy_consumed_kwh, average_fleet_utilization_percent," +
            " average_fuel_economy_kmpl, total_maintenance_cost, total_fuel_cost," +
            " total_alert_count)" +
            " VALUES (@fleet_id, @statistic_date, @active_vehicle_count, @total_trips," +
            " @total_distance_km, @total_duration_hours, @total_fuel_consumed_liters," +
            " @total_energy_consumed_kwh, @average_fleet_utilization_percent," +
            " @average_fuel_economy_kmpl, @total_maintenance_cost, @total_fuel_cost," +
            " @total_alert_count)" +
            " RETURNING statistic_id";

        BindParameters(command, fleetDailyStatistic, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long statisticId = await dataReader.GetFieldValueAsync<long>(0);
        return statisticId;
    }

    public async Task<FleetDailyStatistic?> FindByIdAsync(long statisticId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT statistic_id, fleet_id, statistic_date, active_vehicle_count," +
            " total_trips, total_distance_km, total_duration_hours," +
            " total_fuel_consumed_liters, total_energy_consumed_kwh," +
            " average_fleet_utilization_percent, average_fuel_economy_kmpl," +
            " total_maintenance_cost, total_fuel_cost, total_alert_count, created_at" +
            " FROM fleet_daily_statistics" +
            " WHERE statistic_id = @statistic_id";

        StaticUtilities.AddParameter(command, "@statistic_id", statisticId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        FleetDailyStatistic fleetDailyStatistic = await MapRowAsync(dataReader);
        return fleetDailyStatistic;
    }

    public async Task<List<FleetDailyStatistic>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT statistic_id, fleet_id, statistic_date, active_vehicle_count," +
            " total_trips, total_distance_km, total_duration_hours," +
            " total_fuel_consumed_liters, total_energy_consumed_kwh," +
            " average_fleet_utilization_percent, average_fuel_economy_kmpl," +
            " total_maintenance_cost, total_fuel_cost, total_alert_count, created_at" +
            " FROM fleet_daily_statistics" +
            " ORDER BY statistic_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<FleetDailyStatistic> fleetDailyStatistics = [];
        while (await dataReader.ReadAsync()) {
            FleetDailyStatistic fleetDailyStatistic = await MapRowAsync(dataReader);
            fleetDailyStatistics.Add(fleetDailyStatistic);
        }
        return fleetDailyStatistics;
    }

    public async Task<bool> UpdateAsync(FleetDailyStatistic fleetDailyStatistic) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE fleet_daily_statistics" +
            " SET fleet_id = @fleet_id," +
            " statistic_date = @statistic_date," +
            " active_vehicle_count = @active_vehicle_count," +
            " total_trips = @total_trips," +
            " total_distance_km = @total_distance_km," +
            " total_duration_hours = @total_duration_hours," +
            " total_fuel_consumed_liters = @total_fuel_consumed_liters," +
            " total_energy_consumed_kwh = @total_energy_consumed_kwh," +
            " average_fleet_utilization_percent = @average_fleet_utilization_percent," +
            " average_fuel_economy_kmpl = @average_fuel_economy_kmpl," +
            " total_maintenance_cost = @total_maintenance_cost," +
            " total_fuel_cost = @total_fuel_cost," +
            " total_alert_count = @total_alert_count" +
            " WHERE statistic_id = @statistic_id";

        BindParameters(command, fleetDailyStatistic, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long statisticId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM fleet_daily_statistics" +
            " WHERE statistic_id = @statistic_id";

        StaticUtilities.AddParameter(command, "@statistic_id", statisticId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, FleetDailyStatistic fleetDailyStatistic, bool includeId) {
        StaticUtilities.AddParameter(command, "@fleet_id", fleetDailyStatistic.FleetId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@statistic_date", fleetDailyStatistic.StatisticDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@active_vehicle_count", fleetDailyStatistic.ActiveVehicleCount, DbType.Int32);
        StaticUtilities.AddParameter(command, "@total_trips", fleetDailyStatistic.TotalTrips, DbType.Int32);
        StaticUtilities.AddParameter(command, "@total_distance_km", fleetDailyStatistic.TotalDistanceKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_duration_hours", fleetDailyStatistic.TotalDurationHours, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_fuel_consumed_liters", fleetDailyStatistic.TotalFuelConsumedLiters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_energy_consumed_kwh", fleetDailyStatistic.TotalEnergyConsumedKwh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@average_fleet_utilization_percent", fleetDailyStatistic.AverageFleetUtilizationPercent, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@average_fuel_economy_kmpl", fleetDailyStatistic.AverageFuelEconomyKmpl, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_maintenance_cost", fleetDailyStatistic.TotalMaintenanceCost, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_fuel_cost", fleetDailyStatistic.TotalFuelCost, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_alert_count", fleetDailyStatistic.TotalAlertCount, DbType.Int32);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@statistic_id", fleetDailyStatistic.StatisticId, DbType.Int64);
        }
    }

    private static async Task<FleetDailyStatistic> MapRowAsync(DbDataReader dataReader) {
        FleetDailyStatistic fleetDailyStatistic = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<DateOnly>(2),
            await dataReader.GetFieldValueAsync<int>(3),
            await dataReader.GetFieldValueAsync<int>(4),
            await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<decimal>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<decimal>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<decimal>(12),
            await dataReader.GetFieldValueAsync<int>(13),
            await dataReader.GetFieldValueAsync<DateTime>(14)
        );
        return fleetDailyStatistic;
    }
}
