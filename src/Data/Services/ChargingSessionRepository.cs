namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using ChargingSession = Models.ChargingSession;
using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;

public sealed class ChargingSessionRepository {
    private readonly DbDataSource dataSource;

    public ChargingSessionRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(ChargingSession chargingSession) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO charging_sessions" +
            " (vehicle_id, driver_id, session_start_timestamp, session_end_timestamp," +
            " charging_station_name, charging_station_location, latitude, longitude," +
            " charger_type, start_charge_percent, end_charge_percent," +
            " energy_delivered_kwh, charging_rate_kw, cost_per_kwh, total_cost," +
            " session_duration_minutes, payment_method, receipt_number, notes)" +
            " VALUES (@vehicle_id, @driver_id, @session_start_timestamp, @session_end_timestamp," +
            " @charging_station_name, @charging_station_location, @latitude, @longitude," +
            " @charger_type, @start_charge_percent, @end_charge_percent," +
            " @energy_delivered_kwh, @charging_rate_kw, @cost_per_kwh, @total_cost," +
            " @session_duration_minutes, @payment_method, @receipt_number, @notes)" +
            " RETURNING charging_session_id";

        BindParameters(command, chargingSession, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long chargingSessionId = await dataReader.GetFieldValueAsync<long>(0);
        return chargingSessionId;
    }

    public async Task<ChargingSession?> FindByIdAsync(long chargingSessionId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT charging_session_id, vehicle_id, driver_id," +
            " session_start_timestamp, session_end_timestamp," +
            " charging_station_name, charging_station_location, latitude, longitude," +
            " charger_type, start_charge_percent, end_charge_percent," +
            " energy_delivered_kwh, charging_rate_kw, cost_per_kwh, total_cost," +
            " session_duration_minutes, payment_method, receipt_number, notes, created_at" +
            " FROM charging_sessions" +
            " WHERE charging_session_id = @charging_session_id";

        StaticUtilities.AddParameter(command, "@charging_session_id", chargingSessionId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        ChargingSession chargingSession = await MapRowAsync(dataReader);
        return chargingSession;
    }

    public async Task<List<ChargingSession>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT charging_session_id, vehicle_id, driver_id," +
            " session_start_timestamp, session_end_timestamp," +
            " charging_station_name, charging_station_location, latitude, longitude," +
            " charger_type, start_charge_percent, end_charge_percent," +
            " energy_delivered_kwh, charging_rate_kw, cost_per_kwh, total_cost," +
            " session_duration_minutes, payment_method, receipt_number, notes, created_at" +
            " FROM charging_sessions" +
            " ORDER BY charging_session_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<ChargingSession> chargingSessions = [];
        while (await dataReader.ReadAsync()) {
            ChargingSession chargingSession = await MapRowAsync(dataReader);
            chargingSessions.Add(chargingSession);
        }
        return chargingSessions;
    }

    public async Task<bool> UpdateAsync(ChargingSession chargingSession) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE charging_sessions" +
            " SET vehicle_id = @vehicle_id," +
            " driver_id = @driver_id," +
            " session_start_timestamp = @session_start_timestamp," +
            " session_end_timestamp = @session_end_timestamp," +
            " charging_station_name = @charging_station_name," +
            " charging_station_location = @charging_station_location," +
            " latitude = @latitude," +
            " longitude = @longitude," +
            " charger_type = @charger_type," +
            " start_charge_percent = @start_charge_percent," +
            " end_charge_percent = @end_charge_percent," +
            " energy_delivered_kwh = @energy_delivered_kwh," +
            " charging_rate_kw = @charging_rate_kw," +
            " cost_per_kwh = @cost_per_kwh," +
            " total_cost = @total_cost," +
            " session_duration_minutes = @session_duration_minutes," +
            " payment_method = @payment_method," +
            " receipt_number = @receipt_number," +
            " notes = @notes" +
            " WHERE charging_session_id = @charging_session_id";

        BindParameters(command, chargingSession, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long chargingSessionId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM charging_sessions" +
            " WHERE charging_session_id = @charging_session_id";

        StaticUtilities.AddParameter(command, "@charging_session_id", chargingSessionId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, ChargingSession chargingSession, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", chargingSession.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@driver_id", chargingSession.DriverId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@session_start_timestamp", chargingSession.SessionStartTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@session_end_timestamp", chargingSession.SessionEndTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@charging_station_name", chargingSession.ChargingStationName, DbType.String);
        StaticUtilities.AddParameter(command, "@charging_station_location", chargingSession.ChargingStationLocation, DbType.String);
        StaticUtilities.AddParameter(command, "@latitude", chargingSession.Latitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@longitude", chargingSession.Longitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@charger_type", chargingSession.ChargerType, DbType.String);
        StaticUtilities.AddParameter(command, "@start_charge_percent", chargingSession.StartChargePercent, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@end_charge_percent", chargingSession.EndChargePercent, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@energy_delivered_kwh", chargingSession.EnergyDeliveredKwh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@charging_rate_kw", chargingSession.ChargingRateKw, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@cost_per_kwh", chargingSession.CostPerKwh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_cost", chargingSession.TotalCost, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@session_duration_minutes", chargingSession.SessionDurationMinutes, DbType.Int32);
        StaticUtilities.AddParameter(command, "@payment_method", chargingSession.PaymentMethod, DbType.String);
        StaticUtilities.AddParameter(command, "@receipt_number", chargingSession.ReceiptNumber, DbType.String);
        StaticUtilities.AddParameter(command, "@notes", chargingSession.Notes, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@charging_session_id", chargingSession.ChargingSessionId, DbType.Int64);
        }
    }

    private static async Task<ChargingSession> MapRowAsync(DbDataReader dataReader) {
        ChargingSession chargingSession = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.IsDBNullAsync(2) ? null : await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.GetFieldValueAsync<DateTime>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<DateTime>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<string>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<decimal>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<decimal>(12),
            await dataReader.IsDBNullAsync(13) ? null : await dataReader.GetFieldValueAsync<decimal>(13),
            await dataReader.IsDBNullAsync(14) ? null : await dataReader.GetFieldValueAsync<decimal>(14),
            await dataReader.IsDBNullAsync(15) ? null : await dataReader.GetFieldValueAsync<decimal>(15),
            await dataReader.IsDBNullAsync(16) ? null : await dataReader.GetFieldValueAsync<int>(16),
            await dataReader.IsDBNullAsync(17) ? null : await dataReader.GetFieldValueAsync<string>(17),
            await dataReader.IsDBNullAsync(18) ? null : await dataReader.GetFieldValueAsync<string>(18),
            await dataReader.IsDBNullAsync(19) ? null : await dataReader.GetFieldValueAsync<string>(19),
            await dataReader.GetFieldValueAsync<DateTime>(20)
        );
        return chargingSession;
    }
}
