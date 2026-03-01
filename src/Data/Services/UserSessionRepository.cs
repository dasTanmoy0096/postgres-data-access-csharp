namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using UserSession = Models.UserSession;

public sealed class UserSessionRepository {
    private readonly DbDataSource dataSource;

    public UserSessionRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(UserSession userSession) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO user_sessions" +
            " (user_id, session_token, login_timestamp, logout_timestamp," +
            " ip_address, user_agent, is_active)" +
            " VALUES (@user_id, @session_token, @login_timestamp, @logout_timestamp," +
            " @ip_address, @user_agent, @is_active)" +
            " RETURNING session_id";

        BindParameters(command, userSession, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long sessionId = await dataReader.GetFieldValueAsync<long>(0);
        return sessionId;
    }

    public async Task<UserSession?> FindByIdAsync(long sessionId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT session_id, user_id, session_token, login_timestamp," +
            " logout_timestamp, ip_address, user_agent, is_active, created_at" +
            " FROM user_sessions" +
            " WHERE session_id = @session_id";

        StaticUtilities.AddParameter(command, "@session_id", sessionId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        UserSession userSession = await MapRowAsync(dataReader);
        return userSession;
    }

    public async Task<List<UserSession>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT session_id, user_id, session_token, login_timestamp," +
            " logout_timestamp, ip_address, user_agent, is_active, created_at" +
            " FROM user_sessions" +
            " ORDER BY session_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<UserSession> userSessions = [];
        while (await dataReader.ReadAsync()) {
            UserSession userSession = await MapRowAsync(dataReader);
            userSessions.Add(userSession);
        }
        return userSessions;
    }

    public async Task<bool> UpdateAsync(UserSession userSession) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE user_sessions" +
            " SET user_id = @user_id," +
            " session_token = @session_token," +
            " login_timestamp = @login_timestamp," +
            " logout_timestamp = @logout_timestamp," +
            " ip_address = @ip_address," +
            " user_agent = @user_agent," +
            " is_active = @is_active" +
            " WHERE session_id = @session_id";

        BindParameters(command, userSession, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long sessionId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM user_sessions" +
            " WHERE session_id = @session_id";

        StaticUtilities.AddParameter(command, "@session_id", sessionId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, UserSession userSession, bool includeId) {
        StaticUtilities.AddParameter(command, "@user_id", userSession.UserId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@session_token", userSession.SessionToken, DbType.String);
        StaticUtilities.AddParameter(command, "@login_timestamp", userSession.LoginTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@logout_timestamp", userSession.LogoutTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@ip_address", userSession.IpAddress, DbType.String);
        StaticUtilities.AddParameter(command, "@user_agent", userSession.UserAgent, DbType.String);
        StaticUtilities.AddParameter(command, "@is_active", userSession.IsActive, DbType.Boolean);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@session_id", userSession.SessionId, DbType.Int64);
        }
    }

    private static async Task<UserSession> MapRowAsync(DbDataReader dataReader) {
        UserSession userSession = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.GetFieldValueAsync<DateTime>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<DateTime>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.GetFieldValueAsync<bool>(7),
            await dataReader.GetFieldValueAsync<DateTime>(8)
        );
        return userSession;
    }
}
