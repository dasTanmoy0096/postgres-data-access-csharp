namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using FuelTransaction = Models.FuelTransaction;

public sealed class FuelTransactionRepository {
    private readonly DbDataSource dataSource;

    public FuelTransactionRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(FuelTransaction fuelTransaction) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO fuel_transactions" +
            " (vehicle_id, driver_id, transaction_timestamp, fuel_type," +
            " quantity_liters, price_per_liter, total_cost, odometer_km," +
            " is_full_tank, fuel_station_name, fuel_station_location," +
            " latitude, longitude, payment_method, receipt_number, notes)" +
            " VALUES (@vehicle_id, @driver_id, @transaction_timestamp, @fuel_type," +
            " @quantity_liters, @price_per_liter, @total_cost, @odometer_km," +
            " @is_full_tank, @fuel_station_name, @fuel_station_location," +
            " @latitude, @longitude, @payment_method, @receipt_number, @notes)" +
            " RETURNING fuel_transaction_id";

        BindParameters(command, fuelTransaction, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long fuelTransactionId = await dataReader.GetFieldValueAsync<long>(0);
        return fuelTransactionId;
    }

    public async Task<FuelTransaction?> FindByIdAsync(long fuelTransactionId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT fuel_transaction_id, vehicle_id, driver_id, transaction_timestamp," +
            " fuel_type, quantity_liters, price_per_liter, total_cost, odometer_km," +
            " is_full_tank, fuel_station_name, fuel_station_location," +
            " latitude, longitude, payment_method, receipt_number, notes, created_at" +
            " FROM fuel_transactions" +
            " WHERE fuel_transaction_id = @fuel_transaction_id";

        StaticUtilities.AddParameter(command, "@fuel_transaction_id", fuelTransactionId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        FuelTransaction fuelTransaction = await MapRowAsync(dataReader);
        return fuelTransaction;
    }

    public async Task<List<FuelTransaction>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT fuel_transaction_id, vehicle_id, driver_id, transaction_timestamp," +
            " fuel_type, quantity_liters, price_per_liter, total_cost, odometer_km," +
            " is_full_tank, fuel_station_name, fuel_station_location," +
            " latitude, longitude, payment_method, receipt_number, notes, created_at" +
            " FROM fuel_transactions" +
            " ORDER BY fuel_transaction_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<FuelTransaction> fuelTransactions = [];
        while (await dataReader.ReadAsync()) {
            FuelTransaction fuelTransaction = await MapRowAsync(dataReader);
            fuelTransactions.Add(fuelTransaction);
        }
        return fuelTransactions;
    }

    public async Task<bool> UpdateAsync(FuelTransaction fuelTransaction) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE fuel_transactions" +
            " SET vehicle_id = @vehicle_id," +
            " driver_id = @driver_id," +
            " transaction_timestamp = @transaction_timestamp," +
            " fuel_type = @fuel_type," +
            " quantity_liters = @quantity_liters," +
            " price_per_liter = @price_per_liter," +
            " total_cost = @total_cost," +
            " odometer_km = @odometer_km," +
            " is_full_tank = @is_full_tank," +
            " fuel_station_name = @fuel_station_name," +
            " fuel_station_location = @fuel_station_location," +
            " latitude = @latitude," +
            " longitude = @longitude," +
            " payment_method = @payment_method," +
            " receipt_number = @receipt_number," +
            " notes = @notes" +
            " WHERE fuel_transaction_id = @fuel_transaction_id";

        BindParameters(command, fuelTransaction, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long fuelTransactionId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM fuel_transactions" +
            " WHERE fuel_transaction_id = @fuel_transaction_id";

        StaticUtilities.AddParameter(command, "@fuel_transaction_id", fuelTransactionId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, FuelTransaction fuelTransaction, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", fuelTransaction.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@driver_id", fuelTransaction.DriverId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@transaction_timestamp", fuelTransaction.TransactionTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@fuel_type", fuelTransaction.FuelType, DbType.String);
        StaticUtilities.AddParameter(command, "@quantity_liters", fuelTransaction.QuantityLiters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@price_per_liter", fuelTransaction.PricePerLiter, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_cost", fuelTransaction.TotalCost, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@odometer_km", fuelTransaction.OdometerKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@is_full_tank", fuelTransaction.IsFullTank, DbType.Boolean);
        StaticUtilities.AddParameter(command, "@fuel_station_name", fuelTransaction.FuelStationName, DbType.String);
        StaticUtilities.AddParameter(command, "@fuel_station_location", fuelTransaction.FuelStationLocation, DbType.String);
        StaticUtilities.AddParameter(command, "@latitude", fuelTransaction.Latitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@longitude", fuelTransaction.Longitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@payment_method", fuelTransaction.PaymentMethod, DbType.String);
        StaticUtilities.AddParameter(command, "@receipt_number", fuelTransaction.ReceiptNumber, DbType.String);
        StaticUtilities.AddParameter(command, "@notes", fuelTransaction.Notes, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@fuel_transaction_id", fuelTransaction.FuelTransactionId, DbType.Int64);
        }
    }

    private static async Task<FuelTransaction> MapRowAsync(DbDataReader dataReader) {
        FuelTransaction fuelTransaction = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.IsDBNullAsync(2) ? null : await dataReader.GetFieldValueAsync<long>(2),
            await dataReader.GetFieldValueAsync<DateTime>(3),
            await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<decimal>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.GetFieldValueAsync<bool>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<string>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<string>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<decimal>(12),
            await dataReader.IsDBNullAsync(13) ? null : await dataReader.GetFieldValueAsync<decimal>(13),
            await dataReader.IsDBNullAsync(14) ? null : await dataReader.GetFieldValueAsync<string>(14),
            await dataReader.IsDBNullAsync(15) ? null : await dataReader.GetFieldValueAsync<string>(15),
            await dataReader.IsDBNullAsync(16) ? null : await dataReader.GetFieldValueAsync<string>(16),
            await dataReader.GetFieldValueAsync<DateTime>(17)
        );
        return fuelTransaction;
    }
}
