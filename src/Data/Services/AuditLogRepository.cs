namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using AuditLog = Models.AuditLog;
using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;

public sealed class AuditLogRepository {
    private readonly DbDataSource dataSource;

    public AuditLogRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(AuditLog auditLog) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO audit_logs" +
            " (user_id, action_type, action_timestamp, entity_type, entity_id," +
            " action_description, old_values, new_values, ip_address, user_agent," +
            " status, error_message)" +
            " VALUES (@user_id, @action_type, @action_timestamp, @entity_type, @entity_id," +
            " @action_description, @old_values, @new_values, @ip_address, @user_agent," +
            " @status, @error_message)" +
            " RETURNING audit_log_id";

        BindParameters(command, auditLog, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long auditLogId = await dataReader.GetFieldValueAsync<long>(0);
        return auditLogId;
    }

    public async Task<AuditLog?> FindByIdAsync(long auditLogId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT audit_log_id, user_id, action_type, action_timestamp," +
            " entity_type, entity_id, action_description, old_values," +
            " new_values, ip_address, user_agent, status," +
            " error_message, created_at" +
            " FROM audit_logs" +
            " WHERE audit_log_id = @audit_log_id";

        StaticUtilities.AddParameter(command, "@audit_log_id", auditLogId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        AuditLog auditLog = await MapRowAsync(dataReader);
        return auditLog;
    }

    public async Task<List<AuditLog>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT audit_log_id, user_id, action_type, action_timestamp," +
            " entity_type, entity_id, action_description, old_values," +
            " new_values, ip_address, user_agent, status," +
            " error_message, created_at" +
            " FROM audit_logs" +
            " ORDER BY audit_log_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<AuditLog> auditLogs = [];
        while (await dataReader.ReadAsync()) {
            AuditLog auditLog = await MapRowAsync(dataReader);
            auditLogs.Add(auditLog);
        }
        return auditLogs;
    }

    public async Task<bool> UpdateAsync(AuditLog auditLog) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE audit_logs" +
            " SET user_id = @user_id," +
            " action_type = @action_type," +
            " action_timestamp = @action_timestamp," +
            " entity_type = @entity_type," +
            " entity_id = @entity_id," +
            " action_description = @action_description," +
            " old_values = @old_values," +
            " new_values = @new_values," +
            " ip_address = @ip_address," +
            " user_agent = @user_agent," +
            " status = @status," +
            " error_message = @error_message" +
            " WHERE audit_log_id = @audit_log_id";

        BindParameters(command, auditLog, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long auditLogId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM audit_logs" +
            " WHERE audit_log_id = @audit_log_id";

        StaticUtilities.AddParameter(command, "@audit_log_id", auditLogId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, AuditLog auditLog, bool includeId) {
        StaticUtilities.AddParameter(command, "@user_id", auditLog.UserId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@action_type", auditLog.ActionType, DbType.String);
        StaticUtilities.AddParameter(command, "@action_timestamp", auditLog.ActionTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@entity_type", auditLog.EntityType, DbType.String);
        StaticUtilities.AddParameter(command, "@entity_id", auditLog.EntityId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@action_description", auditLog.ActionDescription, DbType.String);
        StaticUtilities.AddParameter(command, "@old_values", auditLog.OldValues, DbType.String);
        StaticUtilities.AddParameter(command, "@new_values", auditLog.NewValues, DbType.String);
        StaticUtilities.AddParameter(command, "@ip_address", auditLog.IpAddress, DbType.String);
        StaticUtilities.AddParameter(command, "@user_agent", auditLog.UserAgent, DbType.String);
        StaticUtilities.AddParameter(command, "@status", auditLog.Status, DbType.String);
        StaticUtilities.AddParameter(command, "@error_message", auditLog.ErrorMessage, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@audit_log_id", auditLog.AuditLogId, DbType.Int64);
        }
    }

    private static async Task<AuditLog> MapRowAsync(DbDataReader dataReader) {
        AuditLog auditLog = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.IsDBNullAsync(1) ? null : await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.GetFieldValueAsync<DateTime>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<long>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<string>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<string>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<string>(10),
            await dataReader.GetFieldValueAsync<string>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<string>(12),
            await dataReader.GetFieldValueAsync<DateTime>(13)
        );
        return auditLog;
    }
}
