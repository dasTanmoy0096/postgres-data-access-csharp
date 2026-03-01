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
using VehicleSensor = Models.VehicleSensor;

public sealed class VehicleSensorRepository {
    private readonly DbDataSource dataSource;

    public VehicleSensorRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(VehicleSensor vehicleSensor) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO vehicle_sensors" +
            " (vehicle_id, sensor_type_id, sensor_serial_number, sensor_manufacturer," +
            " sensor_model, installation_date, calibration_date, next_calibration_date," +
            " sampling_rate_hz, is_active, deactivation_date, notes)" +
            " VALUES (@vehicle_id, @sensor_type_id, @sensor_serial_number, @sensor_manufacturer," +
            " @sensor_model, @installation_date, @calibration_date, @next_calibration_date," +
            " @sampling_rate_hz, @is_active, @deactivation_date, @notes)" +
            " RETURNING vehicle_sensor_id";

        BindParameters(command, vehicleSensor, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long vehicleSensorId = await dataReader.GetFieldValueAsync<long>(0);
        return vehicleSensorId;
    }

    public async Task<VehicleSensor?> FindByIdAsync(long vehicleSensorId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT vehicle_sensor_id, vehicle_id, sensor_type_id, sensor_serial_number," +
            " sensor_manufacturer, sensor_model, installation_date, calibration_date," +
            " next_calibration_date, sampling_rate_hz, is_active, deactivation_date," +
            " notes, created_at, updated_at" +
            " FROM vehicle_sensors" +
            " WHERE vehicle_sensor_id = @vehicle_sensor_id";

        StaticUtilities.AddParameter(command, "@vehicle_sensor_id", vehicleSensorId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        VehicleSensor vehicleSensor = await MapRowAsync(dataReader);
        return vehicleSensor;
    }

    public async Task<List<VehicleSensor>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT vehicle_sensor_id, vehicle_id, sensor_type_id, sensor_serial_number," +
            " sensor_manufacturer, sensor_model, installation_date, calibration_date," +
            " next_calibration_date, sampling_rate_hz, is_active, deactivation_date," +
            " notes, created_at, updated_at" +
            " FROM vehicle_sensors" +
            " ORDER BY vehicle_sensor_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<VehicleSensor> vehicleSensors = [];
        while (await dataReader.ReadAsync()) {
            VehicleSensor vehicleSensor = await MapRowAsync(dataReader);
            vehicleSensors.Add(vehicleSensor);
        }
        return vehicleSensors;
    }

    public async Task<bool> UpdateAsync(VehicleSensor vehicleSensor) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE vehicle_sensors" +
            " SET vehicle_id = @vehicle_id," +
            " sensor_type_id = @sensor_type_id," +
            " sensor_serial_number = @sensor_serial_number," +
            " sensor_manufacturer = @sensor_manufacturer," +
            " sensor_model = @sensor_model," +
            " installation_date = @installation_date," +
            " calibration_date = @calibration_date," +
            " next_calibration_date = @next_calibration_date," +
            " sampling_rate_hz = @sampling_rate_hz," +
            " is_active = @is_active," +
            " deactivation_date = @deactivation_date," +
            " notes = @notes," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE vehicle_sensor_id = @vehicle_sensor_id";

        BindParameters(command, vehicleSensor, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long vehicleSensorId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM vehicle_sensors" +
            " WHERE vehicle_sensor_id = @vehicle_sensor_id";

        StaticUtilities.AddParameter(command, "@vehicle_sensor_id", vehicleSensorId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, VehicleSensor vehicleSensor, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", vehicleSensor.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@sensor_type_id", vehicleSensor.SensorTypeId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@sensor_serial_number", vehicleSensor.SensorSerialNumber, DbType.String);
        StaticUtilities.AddParameter(command, "@sensor_manufacturer", vehicleSensor.SensorManufacturer, DbType.String);
        StaticUtilities.AddParameter(command, "@sensor_model", vehicleSensor.SensorModel, DbType.String);
        StaticUtilities.AddParameter(command, "@installation_date", vehicleSensor.InstallationDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@calibration_date", vehicleSensor.CalibrationDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@next_calibration_date", vehicleSensor.NextCalibrationDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@sampling_rate_hz", vehicleSensor.SamplingRateHz, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@is_active", vehicleSensor.IsActive, DbType.Boolean);
        StaticUtilities.AddParameter(command, "@deactivation_date", vehicleSensor.DeactivationDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@notes", vehicleSensor.Notes, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@vehicle_sensor_id", vehicleSensor.VehicleSensorId, DbType.Int64);
        }
    }

    private static async Task<VehicleSensor> MapRowAsync(DbDataReader dataReader) {
        VehicleSensor vehicleSensor = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<DateOnly>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<DateOnly>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<DateOnly>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<decimal>(9),
            await dataReader.GetFieldValueAsync<bool>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<DateOnly>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<string>(12),
            await dataReader.GetFieldValueAsync<DateTime>(13),
            await dataReader.GetFieldValueAsync<DateTime>(14)
        );
        return vehicleSensor;
    }
}
