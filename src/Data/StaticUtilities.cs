namespace Data;

using DbCommand = System.Data.Common.DbCommand;
using DbDataSource = System.Data.Common.DbDataSource;
using DBNull = System.DBNull;
using DbParameter = System.Data.Common.DbParameter;
using DbType = System.Data.DbType;
using NpgsqlDataSource = Npgsql.NpgsqlDataSource;
using NpgsqlSlimDataSourceBuilder = Npgsql.NpgsqlSlimDataSourceBuilder;

internal sealed class StaticUtilities {
    private StaticUtilities() { }

    private static readonly DbDataSource ApplicationDataSource = InitializeDataSource();

    internal static DbDataSource GetDataSource() {
        return ApplicationDataSource;
    }

    private static NpgsqlDataSource InitializeDataSource() {
        NpgsqlSlimDataSourceBuilder dataSourceBuilder = new();
        dataSourceBuilder.ConnectionStringBuilder.Pooling = false;
        dataSourceBuilder.ConnectionStringBuilder.Host = "localhost";
        dataSourceBuilder.ConnectionStringBuilder.Port = 5432;
        dataSourceBuilder.ConnectionStringBuilder.Database = "your_database";
        dataSourceBuilder.ConnectionStringBuilder.Username = "your_username";
        dataSourceBuilder.ConnectionStringBuilder.Password = "your_password";
        dataSourceBuilder.ConnectionStringBuilder.ApplicationName = "Fleet Telemetry & Analytics System/.NET(C#)";

        NpgsqlDataSource dataSource = dataSourceBuilder.Build();
        return dataSource;
    }

    internal static void AddParameter(DbCommand command, string parameterName, object? value, DbType dbType) {
        DbParameter parameter = command.CreateParameter();
        parameter.ParameterName = parameterName;
        parameter.DbType = dbType;
        parameter.Value = value ?? DBNull.Value;
        command.Parameters.Add(parameter);
    }
}
