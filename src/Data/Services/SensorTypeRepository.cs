namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using SensorType = Models.SensorType;

public sealed class SensorTypeRepository {
    private readonly DbDataSource dataSource;

    public SensorTypeRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(SensorType sensorType) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO sensor_types" +
            " (sensor_type_name, sensor_category, measurement_unit, data_type," +
            " min_value, max_value, description)" +
            " VALUES (@sensor_type_name, @sensor_category, @measurement_unit, @data_type," +
            " @min_value, @max_value, @description)" +
            " RETURNING sensor_type_id";

        BindParameters(command, sensorType, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long sensorTypeId = await dataReader.GetFieldValueAsync<long>(0);
        return sensorTypeId;
    }

    public async Task<SensorType?> FindByIdAsync(long sensorTypeId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT sensor_type_id, sensor_type_name, sensor_category, measurement_unit," +
            " data_type, min_value, max_value, description, created_at" +
            " FROM sensor_types" +
            " WHERE sensor_type_id = @sensor_type_id";

        StaticUtilities.AddParameter(command, "@sensor_type_id", sensorTypeId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        SensorType sensorType = await MapRowAsync(dataReader);
        return sensorType;
    }

    public async Task<List<SensorType>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT sensor_type_id, sensor_type_name, sensor_category, measurement_unit," +
            " data_type, min_value, max_value, description, created_at" +
            " FROM sensor_types" +
            " ORDER BY sensor_type_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<SensorType> sensorTypes = [];
        while (await dataReader.ReadAsync()) {
            SensorType sensorType = await MapRowAsync(dataReader);
            sensorTypes.Add(sensorType);
        }
        return sensorTypes;
    }

    public async Task<bool> UpdateAsync(SensorType sensorType) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE sensor_types" +
            " SET sensor_type_name = @sensor_type_name," +
            " sensor_category = @sensor_category," +
            " measurement_unit = @measurement_unit," +
            " data_type = @data_type," +
            " min_value = @min_value," +
            " max_value = @max_value," +
            " description = @description" +
            " WHERE sensor_type_id = @sensor_type_id";

        BindParameters(command, sensorType, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long sensorTypeId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM sensor_types" +
            " WHERE sensor_type_id = @sensor_type_id";

        StaticUtilities.AddParameter(command, "@sensor_type_id", sensorTypeId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, SensorType sensorType, bool includeId) {
        StaticUtilities.AddParameter(command, "@sensor_type_name", sensorType.SensorTypeName, DbType.String);
        StaticUtilities.AddParameter(command, "@sensor_category", sensorType.SensorCategory, DbType.String);
        StaticUtilities.AddParameter(command, "@measurement_unit", sensorType.MeasurementUnit, DbType.String);
        StaticUtilities.AddParameter(command, "@data_type", sensorType.DataType, DbType.String);
        StaticUtilities.AddParameter(command, "@min_value", sensorType.MinValue, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@max_value", sensorType.MaxValue, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@description", sensorType.Description, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@sensor_type_id", sensorType.SensorTypeId, DbType.Int64);
        }
    }

    private static async Task<SensorType> MapRowAsync(DbDataReader dataReader) {
        SensorType sensorType = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<string>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.GetFieldValueAsync<DateTime>(8)
        );
        return sensorType;
    }
}
