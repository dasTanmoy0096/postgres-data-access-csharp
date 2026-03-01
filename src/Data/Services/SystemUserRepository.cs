namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using SystemUser = Models.SystemUser;

public sealed class SystemUserRepository {
    private readonly DbDataSource dataSource;

    public SystemUserRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(SystemUser systemUser) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO system_users" +
            " (organization_id, username, email, password_hash, first_name," +
            " last_name, role, contact_phone, is_active, last_login_timestamp," +
            " failed_login_attempts, account_locked_until, password_last_changed)" +
            " VALUES (@organization_id, @username, @email, @password_hash, @first_name," +
            " @last_name, @role, @contact_phone, @is_active, @last_login_timestamp," +
            " @failed_login_attempts, @account_locked_until, @password_last_changed)" +
            " RETURNING user_id";

        BindParameters(command, systemUser, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long userId = await dataReader.GetFieldValueAsync<long>(0);
        return userId;
    }

    public async Task<SystemUser?> FindByIdAsync(long userId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT user_id, organization_id, username, email, password_hash," +
            " first_name, last_name, role, contact_phone, is_active," +
            " last_login_timestamp, failed_login_attempts, account_locked_until," +
            " password_last_changed, created_at, updated_at" +
            " FROM system_users" +
            " WHERE user_id = @user_id";

        StaticUtilities.AddParameter(command, "@user_id", userId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        SystemUser systemUser = await MapRowAsync(dataReader);
        return systemUser;
    }

    public async Task<List<SystemUser>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT user_id, organization_id, username, email, password_hash," +
            " first_name, last_name, role, contact_phone, is_active," +
            " last_login_timestamp, failed_login_attempts, account_locked_until," +
            " password_last_changed, created_at, updated_at" +
            " FROM system_users" +
            " ORDER BY user_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<SystemUser> systemUsers = [];
        while (await dataReader.ReadAsync()) {
            SystemUser systemUser = await MapRowAsync(dataReader);
            systemUsers.Add(systemUser);
        }
        return systemUsers;
    }

    public async Task<bool> UpdateAsync(SystemUser systemUser) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE system_users" +
            " SET organization_id = @organization_id," +
            " username = @username," +
            " email = @email," +
            " password_hash = @password_hash," +
            " first_name = @first_name," +
            " last_name = @last_name," +
            " role = @role," +
            " contact_phone = @contact_phone," +
            " is_active = @is_active," +
            " last_login_timestamp = @last_login_timestamp," +
            " failed_login_attempts = @failed_login_attempts," +
            " account_locked_until = @account_locked_until," +
            " password_last_changed = @password_last_changed," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE user_id = @user_id";

        BindParameters(command, systemUser, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long userId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM system_users" +
            " WHERE user_id = @user_id";

        StaticUtilities.AddParameter(command, "@user_id", userId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, SystemUser systemUser, bool includeId) {
        StaticUtilities.AddParameter(command, "@organization_id", systemUser.OrganizationId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@username", systemUser.Username, DbType.String);
        StaticUtilities.AddParameter(command, "@email", systemUser.Email, DbType.String);
        StaticUtilities.AddParameter(command, "@password_hash", systemUser.PasswordHash, DbType.String);
        StaticUtilities.AddParameter(command, "@first_name", systemUser.FirstName, DbType.String);
        StaticUtilities.AddParameter(command, "@last_name", systemUser.LastName, DbType.String);
        StaticUtilities.AddParameter(command, "@role", systemUser.Role, DbType.String);
        StaticUtilities.AddParameter(command, "@contact_phone", systemUser.ContactPhone, DbType.String);
        StaticUtilities.AddParameter(command, "@is_active", systemUser.IsActive, DbType.Boolean);
        StaticUtilities.AddParameter(command, "@last_login_timestamp", systemUser.LastLoginTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@failed_login_attempts", systemUser.FailedLoginAttempts, DbType.Int32);
        StaticUtilities.AddParameter(command, "@account_locked_until", systemUser.AccountLockedUntil, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@password_last_changed", systemUser.PasswordLastChanged, DbType.DateTime2);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@user_id", systemUser.UserId, DbType.Int64);
        }
    }

    private static async Task<SystemUser> MapRowAsync(DbDataReader dataReader) {
        SystemUser systemUser = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<string>(8),
            await dataReader.GetFieldValueAsync<bool>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<DateTime>(10),
            await dataReader.GetFieldValueAsync<int>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<DateTime>(12),
            await dataReader.IsDBNullAsync(13) ? null : await dataReader.GetFieldValueAsync<DateTime>(13),
            await dataReader.GetFieldValueAsync<DateTime>(14),
            await dataReader.GetFieldValueAsync<DateTime>(15)
        );
        return systemUser;
    }
}
