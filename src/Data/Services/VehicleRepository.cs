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
using Vehicle = Models.Vehicle;

public sealed class VehicleRepository {
    private readonly DbDataSource dataSource;

    public VehicleRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(Vehicle vehicle) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO vehicles" +
            " (fleet_id, vehicle_model_id, vehicle_identification_number, license_plate," +
            " registration_number, registration_country, registration_expiry_date," +
            " purchase_date, purchase_price, current_odometer_km, current_engine_hours," +
            " fuel_tank_capacity_liters, battery_capacity_kwh, color, status, is_active," +
            " decommission_date, decommission_reason, notes)" +
            " VALUES (@fleet_id, @vehicle_model_id, @vehicle_identification_number, @license_plate," +
            " @registration_number, @registration_country, @registration_expiry_date," +
            " @purchase_date, @purchase_price, @current_odometer_km, @current_engine_hours," +
            " @fuel_tank_capacity_liters, @battery_capacity_kwh, @color, @status, @is_active," +
            " @decommission_date, @decommission_reason, @notes)" +
            " RETURNING vehicle_id";

        BindParameters(command, vehicle, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long vehicleId = await dataReader.GetFieldValueAsync<long>(0);
        return vehicleId;
    }

    public async Task<Vehicle?> FindByIdAsync(long vehicleId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT vehicle_id, fleet_id, vehicle_model_id, vehicle_identification_number," +
            " license_plate, registration_number, registration_country," +
            " registration_expiry_date, purchase_date, purchase_price," +
            " current_odometer_km, current_engine_hours, fuel_tank_capacity_liters," +
            " battery_capacity_kwh, color, status, is_active, decommission_date," +
            " decommission_reason, notes, created_at, updated_at" +
            " FROM vehicles" +
            " WHERE vehicle_id = @vehicle_id";

        StaticUtilities.AddParameter(command, "@vehicle_id", vehicleId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        Vehicle vehicle = await MapRowAsync(dataReader);
        return vehicle;
    }

    public async Task<List<Vehicle>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT vehicle_id, fleet_id, vehicle_model_id, vehicle_identification_number," +
            " license_plate, registration_number, registration_country," +
            " registration_expiry_date, purchase_date, purchase_price," +
            " current_odometer_km, current_engine_hours, fuel_tank_capacity_liters," +
            " battery_capacity_kwh, color, status, is_active, decommission_date," +
            " decommission_reason, notes, created_at, updated_at" +
            " FROM vehicles" +
            " ORDER BY vehicle_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<Vehicle> vehicles = [];
        while (await dataReader.ReadAsync()) {
            Vehicle vehicle = await MapRowAsync(dataReader);
            vehicles.Add(vehicle);
        }
        return vehicles;
    }

    public async Task<bool> UpdateAsync(Vehicle vehicle) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE vehicles" +
            " SET fleet_id = @fleet_id," +
            " vehicle_model_id = @vehicle_model_id," +
            " vehicle_identification_number = @vehicle_identification_number," +
            " license_plate = @license_plate," +
            " registration_number = @registration_number," +
            " registration_country = @registration_country," +
            " registration_expiry_date = @registration_expiry_date," +
            " purchase_date = @purchase_date," +
            " purchase_price = @purchase_price," +
            " current_odometer_km = @current_odometer_km," +
            " current_engine_hours = @current_engine_hours," +
            " fuel_tank_capacity_liters = @fuel_tank_capacity_liters," +
            " battery_capacity_kwh = @battery_capacity_kwh," +
            " color = @color," +
            " status = @status," +
            " is_active = @is_active," +
            " decommission_date = @decommission_date," +
            " decommission_reason = @decommission_reason," +
            " notes = @notes," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE vehicle_id = @vehicle_id";

        BindParameters(command, vehicle, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long vehicleId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM vehicles" +
            " WHERE vehicle_id = @vehicle_id";

        StaticUtilities.AddParameter(command, "@vehicle_id", vehicleId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, Vehicle vehicle, bool includeId) {
        StaticUtilities.AddParameter(command, "@fleet_id", vehicle.FleetId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@vehicle_model_id", vehicle.VehicleModelId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@vehicle_identification_number", vehicle.VehicleIdentificationNumber, DbType.String);
        StaticUtilities.AddParameter(command, "@license_plate", vehicle.LicensePlate, DbType.String);
        StaticUtilities.AddParameter(command, "@registration_number", vehicle.RegistrationNumber, DbType.String);
        StaticUtilities.AddParameter(command, "@registration_country", vehicle.RegistrationCountry, DbType.String);
        StaticUtilities.AddParameter(command, "@registration_expiry_date", vehicle.RegistrationExpiryDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@purchase_date", vehicle.PurchaseDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@purchase_price", vehicle.PurchasePrice, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@current_odometer_km", vehicle.CurrentOdometerKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@current_engine_hours", vehicle.CurrentEngineHours, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@fuel_tank_capacity_liters", vehicle.FuelTankCapacityLiters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@battery_capacity_kwh", vehicle.BatteryCapacityKwh, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@color", vehicle.Color, DbType.String);
        StaticUtilities.AddParameter(command, "@status", vehicle.Status, DbType.String);
        StaticUtilities.AddParameter(command, "@is_active", vehicle.IsActive, DbType.Boolean);
        StaticUtilities.AddParameter(command, "@decommission_date", vehicle.DecommissionDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@decommission_reason", vehicle.DecommissionReason, DbType.String);
        StaticUtilities.AddParameter(command, "@notes", vehicle.Notes, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@vehicle_id", vehicle.VehicleId, DbType.Int64);
        }
    }

    private static async Task<Vehicle> MapRowAsync(DbDataReader dataReader) {
        Vehicle vehicle = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<DateOnly>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<DateOnly>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<decimal>(9),
            await dataReader.GetFieldValueAsync<decimal>(10),
            await dataReader.GetFieldValueAsync<decimal>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<decimal>(12),
            await dataReader.IsDBNullAsync(13) ? null : await dataReader.GetFieldValueAsync<decimal>(13),
            await dataReader.IsDBNullAsync(14) ? null : await dataReader.GetFieldValueAsync<string>(14),
            await dataReader.GetFieldValueAsync<string>(15),
            await dataReader.GetFieldValueAsync<bool>(16),
            await dataReader.IsDBNullAsync(17) ? null : await dataReader.GetFieldValueAsync<DateOnly>(17),
            await dataReader.IsDBNullAsync(18) ? null : await dataReader.GetFieldValueAsync<string>(18),
            await dataReader.IsDBNullAsync(19) ? null : await dataReader.GetFieldValueAsync<string>(19),
            await dataReader.GetFieldValueAsync<DateTime>(20),
            await dataReader.GetFieldValueAsync<DateTime>(21)
        );
        return vehicle;
    }
}
