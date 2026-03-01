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
using MaintenanceRecord = Models.MaintenanceRecord;

public sealed class MaintenanceRecordRepository {
    private readonly DbDataSource dataSource;

    public MaintenanceRecordRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(MaintenanceRecord maintenanceRecord) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO maintenance_records" +
            " (vehicle_id, maintenance_type_id, scheduled_date, completed_date," +
            " odometer_at_service_km, engine_hours_at_service, service_provider_name," +
            " service_provider_contact, labor_cost, parts_cost, total_cost," +
            " service_description, parts_replaced, next_service_due_km," +
            " next_service_due_date, status)" +
            " VALUES (@vehicle_id, @maintenance_type_id, @scheduled_date, @completed_date," +
            " @odometer_at_service_km, @engine_hours_at_service, @service_provider_name," +
            " @service_provider_contact, @labor_cost, @parts_cost, @total_cost," +
            " @service_description, @parts_replaced, @next_service_due_km," +
            " @next_service_due_date, @status)" +
            " RETURNING maintenance_record_id";

        BindParameters(command, maintenanceRecord, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long maintenanceRecordId = await dataReader.GetFieldValueAsync<long>(0);
        return maintenanceRecordId;
    }

    public async Task<MaintenanceRecord?> FindByIdAsync(long maintenanceRecordId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT maintenance_record_id, vehicle_id, maintenance_type_id," +
            " scheduled_date, completed_date, odometer_at_service_km," +
            " engine_hours_at_service, service_provider_name, service_provider_contact," +
            " labor_cost, parts_cost, total_cost, service_description, parts_replaced," +
            " next_service_due_km, next_service_due_date, status, created_at, updated_at" +
            " FROM maintenance_records" +
            " WHERE maintenance_record_id = @maintenance_record_id";

        StaticUtilities.AddParameter(command, "@maintenance_record_id", maintenanceRecordId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        MaintenanceRecord maintenanceRecord = await MapRowAsync(dataReader);
        return maintenanceRecord;
    }

    public async Task<List<MaintenanceRecord>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT maintenance_record_id, vehicle_id, maintenance_type_id," +
            " scheduled_date, completed_date, odometer_at_service_km," +
            " engine_hours_at_service, service_provider_name, service_provider_contact," +
            " labor_cost, parts_cost, total_cost, service_description, parts_replaced," +
            " next_service_due_km, next_service_due_date, status, created_at, updated_at" +
            " FROM maintenance_records" +
            " ORDER BY maintenance_record_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<MaintenanceRecord> maintenanceRecords = [];
        while (await dataReader.ReadAsync()) {
            MaintenanceRecord maintenanceRecord = await MapRowAsync(dataReader);
            maintenanceRecords.Add(maintenanceRecord);
        }
        return maintenanceRecords;
    }

    public async Task<bool> UpdateAsync(MaintenanceRecord maintenanceRecord) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE maintenance_records" +
            " SET vehicle_id = @vehicle_id," +
            " maintenance_type_id = @maintenance_type_id," +
            " scheduled_date = @scheduled_date," +
            " completed_date = @completed_date," +
            " odometer_at_service_km = @odometer_at_service_km," +
            " engine_hours_at_service = @engine_hours_at_service," +
            " service_provider_name = @service_provider_name," +
            " service_provider_contact = @service_provider_contact," +
            " labor_cost = @labor_cost," +
            " parts_cost = @parts_cost," +
            " total_cost = @total_cost," +
            " service_description = @service_description," +
            " parts_replaced = @parts_replaced," +
            " next_service_due_km = @next_service_due_km," +
            " next_service_due_date = @next_service_due_date," +
            " status = @status," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE maintenance_record_id = @maintenance_record_id";

        BindParameters(command, maintenanceRecord, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long maintenanceRecordId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM maintenance_records" +
            " WHERE maintenance_record_id = @maintenance_record_id";

        StaticUtilities.AddParameter(command, "@maintenance_record_id", maintenanceRecordId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, MaintenanceRecord maintenanceRecord, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", maintenanceRecord.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@maintenance_type_id", maintenanceRecord.MaintenanceTypeId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@scheduled_date", maintenanceRecord.ScheduledDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@completed_date", maintenanceRecord.CompletedDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@odometer_at_service_km", maintenanceRecord.OdometerAtServiceKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@engine_hours_at_service", maintenanceRecord.EngineHoursAtService, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@service_provider_name", maintenanceRecord.ServiceProviderName, DbType.String);
        StaticUtilities.AddParameter(command, "@service_provider_contact", maintenanceRecord.ServiceProviderContact, DbType.String);
        StaticUtilities.AddParameter(command, "@labor_cost", maintenanceRecord.LaborCost, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@parts_cost", maintenanceRecord.PartsCost, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_cost", maintenanceRecord.TotalCost, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@service_description", maintenanceRecord.ServiceDescription, DbType.String);
        StaticUtilities.AddParameter(command, "@parts_replaced", maintenanceRecord.PartsReplaced, DbType.String);
        StaticUtilities.AddParameter(command, "@next_service_due_km", maintenanceRecord.NextServiceDueKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@next_service_due_date", maintenanceRecord.NextServiceDueDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@status", maintenanceRecord.Status, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@maintenance_record_id", maintenanceRecord.MaintenanceRecordId, DbType.Int64);
        }
    }

    private static async Task<MaintenanceRecord> MapRowAsync(DbDataReader dataReader) {
        MaintenanceRecord maintenanceRecord = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<DateOnly>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<DateOnly>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<string>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<decimal>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<decimal>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<string>(12),
            await dataReader.IsDBNullAsync(13) ? null : await dataReader.GetFieldValueAsync<string>(13),
            await dataReader.IsDBNullAsync(14) ? null : await dataReader.GetFieldValueAsync<decimal>(14),
            await dataReader.IsDBNullAsync(15) ? null : await dataReader.GetFieldValueAsync<DateOnly>(15),
            await dataReader.GetFieldValueAsync<string>(16),
            await dataReader.GetFieldValueAsync<DateTime>(17),
            await dataReader.GetFieldValueAsync<DateTime>(18)
        );
        return maintenanceRecord;
    }
}
