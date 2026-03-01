namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using DriverVehicleAssignment = Models.DriverVehicleAssignment;

public sealed class DriverVehicleAssignmentRepository {
    private readonly DbDataSource dataSource;

    public DriverVehicleAssignmentRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(DriverVehicleAssignment driverVehicleAssignment) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO driver_vehicle_assignments" +
            " (driver_id, vehicle_id, assignment_start_timestamp," +
            " assignment_end_timestamp, is_primary_driver, notes)" +
            " VALUES (@driver_id, @vehicle_id, @assignment_start_timestamp," +
            " @assignment_end_timestamp, @is_primary_driver, @notes)" +
            " RETURNING assignment_id";

        BindParameters(command, driverVehicleAssignment, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long assignmentId = await dataReader.GetFieldValueAsync<long>(0);
        return assignmentId;
    }

    public async Task<DriverVehicleAssignment?> FindByIdAsync(long assignmentId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT assignment_id, driver_id, vehicle_id, assignment_start_timestamp," +
            " assignment_end_timestamp, is_primary_driver, notes, created_at" +
            " FROM driver_vehicle_assignments" +
            " WHERE assignment_id = @assignment_id";

        StaticUtilities.AddParameter(command, "@assignment_id", assignmentId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        DriverVehicleAssignment driverVehicleAssignment = await MapRowAsync(dataReader);
        return driverVehicleAssignment;
    }

    public async Task<List<DriverVehicleAssignment>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT assignment_id, driver_id, vehicle_id, assignment_start_timestamp," +
            " assignment_end_timestamp, is_primary_driver, notes, created_at" +
            " FROM driver_vehicle_assignments" +
            " ORDER BY assignment_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<DriverVehicleAssignment> driverVehicleAssignments = [];
        while (await dataReader.ReadAsync()) {
            DriverVehicleAssignment driverVehicleAssignment = await MapRowAsync(dataReader);
            driverVehicleAssignments.Add(driverVehicleAssignment);
        }
        return driverVehicleAssignments;
    }

    public async Task<bool> UpdateAsync(DriverVehicleAssignment driverVehicleAssignment) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE driver_vehicle_assignments" +
            " SET driver_id = @driver_id," +
            " vehicle_id = @vehicle_id," +
            " assignment_start_timestamp = @assignment_start_timestamp," +
            " assignment_end_timestamp = @assignment_end_timestamp," +
            " is_primary_driver = @is_primary_driver," +
            " notes = @notes" +
            " WHERE assignment_id = @assignment_id";

        BindParameters(command, driverVehicleAssignment, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long assignmentId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM driver_vehicle_assignments" +
            " WHERE assignment_id = @assignment_id";

        StaticUtilities.AddParameter(command, "@assignment_id", assignmentId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, DriverVehicleAssignment driverVehicleAssignment, bool includeId) {
        StaticUtilities.AddParameter(command, "@driver_id", driverVehicleAssignment.DriverId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@vehicle_id", driverVehicleAssignment.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@assignment_start_timestamp", driverVehicleAssignment.AssignmentStartTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@assignment_end_timestamp", driverVehicleAssignment.AssignmentEndTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@is_primary_driver", driverVehicleAssignment.IsPrimaryDriver, DbType.Boolean);
        StaticUtilities.AddParameter(command, "@notes", driverVehicleAssignment.Notes, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@assignment_id", driverVehicleAssignment.AssignmentId, DbType.Int64);
        }
    }

    private static async Task<DriverVehicleAssignment> MapRowAsync(DbDataReader dataReader) {
        DriverVehicleAssignment driverVehicleAssignment = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.GetFieldValueAsync<DateTime>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<DateTime>(4),
            await dataReader.GetFieldValueAsync<bool>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.GetFieldValueAsync<DateTime>(7)
        );
        return driverVehicleAssignment;
    }
}
