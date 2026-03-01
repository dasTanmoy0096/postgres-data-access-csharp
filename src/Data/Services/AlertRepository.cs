namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using Alert = Models.Alert;
using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;

public sealed class AlertRepository {
    private readonly DbDataSource dataSource;

    public AlertRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(Alert alert) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO alerts" +
            " (alert_rule_id, vehicle_id, driver_id, alert_timestamp," +
            " severity_level, alert_message, alert_details," +
            " latitude, longitude, odometer_km," +
            " is_acknowledged, acknowledged_by, acknowledged_at, resolution_notes)" +
            " VALUES (@alert_rule_id, @vehicle_id, @driver_id, @alert_timestamp," +
            " @severity_level, @alert_message, @alert_details," +
            " @latitude, @longitude, @odometer_km," +
            " @is_acknowledged, @acknowledged_by, @acknowledged_at, @resolution_notes)" +
            " RETURNING alert_id";

        BindParameters(command, alert, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long alertId = await dataReader.GetFieldValueAsync<long>(0);
        return alertId;
    }

    public async Task<Alert?> FindByIdAsync(long alertId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT alert_id, alert_rule_id, vehicle_id, driver_id, alert_timestamp," +
            " severity_level, alert_message, alert_details," +
            " latitude, longitude, odometer_km," +
            " is_acknowledged, acknowledged_by, acknowledged_at, resolution_notes, created_at" +
            " FROM alerts" +
            " WHERE alert_id = @alert_id";

        StaticUtilities.AddParameter(command, "@alert_id", alertId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        Alert alert = await MapRowAsync(dataReader);
        return alert;
    }

    public async Task<List<Alert>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT alert_id, alert_rule_id, vehicle_id, driver_id, alert_timestamp," +
            " severity_level, alert_message, alert_details," +
            " latitude, longitude, odometer_km," +
            " is_acknowledged, acknowledged_by, acknowledged_at, resolution_notes, created_at" +
            " FROM alerts" +
            " ORDER BY alert_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<Alert> alerts = [];
        while (await dataReader.ReadAsync()) {
            Alert alert = await MapRowAsync(dataReader);
            alerts.Add(alert);
        }
        return alerts;
    }

    public async Task<bool> UpdateAsync(Alert alert) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE alerts" +
            " SET alert_rule_id = @alert_rule_id," +
            " vehicle_id = @vehicle_id," +
            " driver_id = @driver_id," +
            " alert_timestamp = @alert_timestamp," +
            " severity_level = @severity_level," +
            " alert_message = @alert_message," +
            " alert_details = @alert_details," +
            " latitude = @latitude," +
            " longitude = @longitude," +
            " odometer_km = @odometer_km," +
            " is_acknowledged = @is_acknowledged," +
            " acknowledged_by = @acknowledged_by," +
            " acknowledged_at = @acknowledged_at," +
            " resolution_notes = @resolution_notes" +
            " WHERE alert_id = @alert_id";

        BindParameters(command, alert, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long alertId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM alerts" +
            " WHERE alert_id = @alert_id";

        StaticUtilities.AddParameter(command, "@alert_id", alertId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, Alert alert, bool includeId) {
        StaticUtilities.AddParameter(command, "@alert_rule_id", alert.AlertRuleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@vehicle_id", alert.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@driver_id", alert.DriverId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@alert_timestamp", alert.AlertTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@severity_level", alert.SeverityLevel, DbType.String);
        StaticUtilities.AddParameter(command, "@alert_message", alert.AlertMessage, DbType.String);
        StaticUtilities.AddParameter(command, "@alert_details", alert.AlertDetails, DbType.String);
        StaticUtilities.AddParameter(command, "@latitude", alert.Latitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@longitude", alert.Longitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@odometer_km", alert.OdometerKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@is_acknowledged", alert.IsAcknowledged, DbType.Boolean);
        StaticUtilities.AddParameter(command, "@acknowledged_by", alert.AcknowledgedBy, DbType.String);
        StaticUtilities.AddParameter(command, "@acknowledged_at", alert.AcknowledgedAt, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@resolution_notes", alert.ResolutionNotes, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@alert_id", alert.AlertId, DbType.Int64);
        }
    }

    private static async Task<Alert> MapRowAsync(DbDataReader dataReader) {
        Alert alert = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<long>(3),
            await dataReader.GetFieldValueAsync<DateTime>(4),
            await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<decimal>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.GetFieldValueAsync<bool>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<string>(12),
            await dataReader.IsDBNullAsync(13) ? null : await dataReader.GetFieldValueAsync<DateTime>(13),
            await dataReader.IsDBNullAsync(14) ? null : await dataReader.GetFieldValueAsync<string>(14),
            await dataReader.GetFieldValueAsync<DateTime>(15)
        );
        return alert;
    }
}
