namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using VehicleModel = Models.VehicleModel;

public sealed class VehicleModelRepository {
    private readonly DbDataSource dataSource;

    public VehicleModelRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(VehicleModel vehicleModel) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO vehicle_models" +
            " (vehicle_make_id, model_name, model_year, vehicle_type, fuel_type," +
            " engine_capacity_liters, transmission_type, drivetrain, seating_capacity," +
            " cargo_capacity_cubic_meters, gross_vehicle_weight_kg)" +
            " VALUES (@vehicle_make_id, @model_name, @model_year, @vehicle_type, @fuel_type," +
            " @engine_capacity_liters, @transmission_type, @drivetrain, @seating_capacity," +
            " @cargo_capacity_cubic_meters, @gross_vehicle_weight_kg)" +
            " RETURNING vehicle_model_id";

        BindParameters(command, vehicleModel, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long vehicleModelId = await dataReader.GetFieldValueAsync<long>(0);
        return vehicleModelId;
    }

    public async Task<VehicleModel?> FindByIdAsync(long vehicleModelId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT vehicle_model_id, vehicle_make_id, model_name, model_year, vehicle_type," +
            " fuel_type, engine_capacity_liters, transmission_type, drivetrain, seating_capacity," +
            " cargo_capacity_cubic_meters, gross_vehicle_weight_kg, created_at" +
            " FROM vehicle_models" +
            " WHERE vehicle_model_id = @vehicle_model_id";

        StaticUtilities.AddParameter(command, "@vehicle_model_id", vehicleModelId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        VehicleModel vehicleModel = await MapRowAsync(dataReader);
        return vehicleModel;
    }

    public async Task<List<VehicleModel>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT vehicle_model_id, vehicle_make_id, model_name, model_year, vehicle_type," +
            " fuel_type, engine_capacity_liters, transmission_type, drivetrain, seating_capacity," +
            " cargo_capacity_cubic_meters, gross_vehicle_weight_kg, created_at" +
            " FROM vehicle_models" +
            " ORDER BY vehicle_model_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<VehicleModel> vehicleModels = [];
        while (await dataReader.ReadAsync()) {
            VehicleModel vehicleModel = await MapRowAsync(dataReader);
            vehicleModels.Add(vehicleModel);
        }
        return vehicleModels;
    }

    public async Task<bool> UpdateAsync(VehicleModel vehicleModel) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE vehicle_models" +
            " SET vehicle_make_id = @vehicle_make_id," +
            " model_name = @model_name," +
            " model_year = @model_year," +
            " vehicle_type = @vehicle_type," +
            " fuel_type = @fuel_type," +
            " engine_capacity_liters = @engine_capacity_liters," +
            " transmission_type = @transmission_type," +
            " drivetrain = @drivetrain," +
            " seating_capacity = @seating_capacity," +
            " cargo_capacity_cubic_meters = @cargo_capacity_cubic_meters," +
            " gross_vehicle_weight_kg = @gross_vehicle_weight_kg" +
            " WHERE vehicle_model_id = @vehicle_model_id";

        BindParameters(command, vehicleModel, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long vehicleModelId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM vehicle_models" +
            " WHERE vehicle_model_id = @vehicle_model_id";

        StaticUtilities.AddParameter(command, "@vehicle_model_id", vehicleModelId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, VehicleModel vehicleModel, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_make_id", vehicleModel.VehicleMakeId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@model_name", vehicleModel.ModelName, DbType.String);
        StaticUtilities.AddParameter(command, "@model_year", vehicleModel.ModelYear, DbType.Int32);
        StaticUtilities.AddParameter(command, "@vehicle_type", vehicleModel.VehicleType, DbType.String);
        StaticUtilities.AddParameter(command, "@fuel_type", vehicleModel.FuelType, DbType.String);
        StaticUtilities.AddParameter(command, "@engine_capacity_liters", vehicleModel.EngineCapacityLiters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@transmission_type", vehicleModel.TransmissionType, DbType.String);
        StaticUtilities.AddParameter(command, "@drivetrain", vehicleModel.Drivetrain, DbType.String);
        StaticUtilities.AddParameter(command, "@seating_capacity", vehicleModel.SeatingCapacity, DbType.Int32);
        StaticUtilities.AddParameter(command, "@cargo_capacity_cubic_meters", vehicleModel.CargoCapacityCubicMeters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@gross_vehicle_weight_kg", vehicleModel.GrossVehicleWeightKg, DbType.Decimal);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@vehicle_model_id", vehicleModel.VehicleModelId, DbType.Int64);
        }
    }

    private static async Task<VehicleModel> MapRowAsync(DbDataReader dataReader) {
        VehicleModel vehicleModel = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.GetFieldValueAsync<int>(3),
            await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<string>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<int>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<decimal>(11),
            await dataReader.GetFieldValueAsync<DateTime>(12)
        );
        return vehicleModel;
    }
}
