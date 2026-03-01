namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using DateTimeKind = System.DateTimeKind;
using Fact = Xunit.FactAttribute;
using FuelTransaction = Data.Models.FuelTransaction;
using FuelTransactionRepository = Data.Services.FuelTransactionRepository;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class FuelTransactionRepositoryTests {
    private readonly long driverId;
    private readonly long vehicleId;

    public FuelTransactionRepositoryTests(TestDataFixture testDataFixture) {
        driverId = testDataFixture.GetDriverId();
        vehicleId = testDataFixture.GetVehicleId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnFuelTransaction_WhenIdExists() {
        FuelTransactionRepository repository = new();

        DateTime transactionTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        FuelTransaction testTransaction = new(
            0L, vehicleId, driverId, transactionTimestamp,
            "Diesel", 60.00m, 1.85m, 111.00m,
            35000.00m, true, "Shell Station", "123 Main St",
            40.71278000m, -74.00594000m, "credit_card", "RCP-001", "Regular fill",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTransaction);

        FuelTransaction? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FuelTransactionId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(transactionTimestamp, found.TransactionTimestamp);
        Assert.Equal("Diesel", found.FuelType);
        Assert.Equal(60.00m, found.QuantityLiters);
        Assert.Equal(1.85m, found.PricePerLiter);
        Assert.Equal(111.00m, found.TotalCost);
        Assert.Equal(35000.00m, found.OdometerKm);
        Assert.True(found.IsFullTank);
        Assert.Equal("Shell Station", found.FuelStationName);
        Assert.Equal("123 Main St", found.FuelStationLocation);
        Assert.Equal(40.71278000m, found.Latitude);
        Assert.Equal(-74.00594000m, found.Longitude);
        Assert.Equal("credit_card", found.PaymentMethod);
        Assert.Equal("RCP-001", found.ReceiptNumber);
        Assert.Equal("Regular fill", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        FuelTransactionRepository repository = new();

        FuelTransaction testTransaction = new(
            0L, vehicleId, null, DateTime.Now,
            "Gasoline", 10.00m, null, null,
            null, false, null, null,
            null, null, null, null, null,
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTransaction);

        FuelTransaction? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FuelTransactionId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Null(found.DriverId);
        Assert.NotEqual(DateTime.MinValue, found.TransactionTimestamp);
        Assert.Equal("Gasoline", found.FuelType);
        Assert.Equal(10.00m, found.QuantityLiters);
        Assert.Null(found.PricePerLiter);
        Assert.Null(found.TotalCost);
        Assert.Null(found.OdometerKm);
        Assert.False(found.IsFullTank);
        Assert.Null(found.FuelStationName);
        Assert.Null(found.FuelStationLocation);
        Assert.Null(found.Latitude);
        Assert.Null(found.Longitude);
        Assert.Null(found.PaymentMethod);
        Assert.Null(found.ReceiptNumber);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        FuelTransactionRepository repository = new();

        FuelTransaction? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        FuelTransactionRepository repository = new();

        FuelTransaction testTransaction = new(
            0L, vehicleId, driverId, DateTime.Now,
            "Gasoline", 30.00m, 1.70m, 51.00m,
            32000.00m, false, "Chevron Station", "200 Gas Ln",
            34.05220000m, -118.24360000m, "debit_card", "RCP-ALL-001", "Partial fill",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTransaction);

        List<FuelTransaction> transactions = await repository.FindAllAsync();

        Assert.True(transactions.Count >= 1);

        bool found = false;
        foreach (FuelTransaction transaction in transactions) {
            if (transaction.FuelTransactionId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyFuelTransaction_WhenIdExists() {
        FuelTransactionRepository repository = new();

        FuelTransaction testTransaction = new(
            0L, vehicleId, driverId, DateTime.Now,
            "Gasoline", 40.00m, 1.50m, 60.00m,
            30000.00m, false, "Quick Stop", "300 Fuel Rd",
            39.95230000m, -75.16370000m, "cash", "RCP-INI-001", "Initial fill",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTransaction);

        DateTime updatedTransactionTimestamp = new(DateTime.Now.Ticks / 10 * 10, DateTimeKind.Local);
        FuelTransaction updatedTransaction = new(
            insertedId, vehicleId, driverId, updatedTransactionTimestamp,
            "Diesel", 55.00m, 1.90m, 104.50m,
            30500.00m, true, "BP Station", "456 Oak Ave",
            34.05224000m, -118.24368000m, "debit_card", "RCP-UPD-001", "Updated fill",
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedTransaction);
        Assert.True(updateResult);

        FuelTransaction? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FuelTransactionId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Equal(driverId, found.DriverId);
        Assert.Equal(updatedTransactionTimestamp, found.TransactionTimestamp);
        Assert.Equal("Diesel", found.FuelType);
        Assert.Equal(55.00m, found.QuantityLiters);
        Assert.Equal(1.90m, found.PricePerLiter);
        Assert.Equal(104.50m, found.TotalCost);
        Assert.Equal(30500.00m, found.OdometerKm);
        Assert.True(found.IsFullTank);
        Assert.Equal("BP Station", found.FuelStationName);
        Assert.Equal("456 Oak Ave", found.FuelStationLocation);
        Assert.Equal(34.05224000m, found.Latitude);
        Assert.Equal(-118.24368000m, found.Longitude);
        Assert.Equal("debit_card", found.PaymentMethod);
        Assert.Equal("RCP-UPD-001", found.ReceiptNumber);
        Assert.Equal("Updated fill", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        FuelTransactionRepository repository = new();

        FuelTransaction testTransaction = new(
            0L, vehicleId, driverId, DateTime.Now,
            "Gasoline", 40.00m, 1.50m, 60.00m,
            30000.00m, false, "Quick Stop", "300 Fuel Rd",
            39.95230000m, -75.16370000m, "cash", "RCP-INI-001", "Initial fill",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTransaction);

        FuelTransaction updatedTransaction = new(
            insertedId, vehicleId, null, DateTime.Now,
            "E85", 25.00m, null, null,
            null, true, null, null,
            null, null, null, null, null,
            DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedTransaction);
        Assert.True(updateResult);

        FuelTransaction? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FuelTransactionId);
        Assert.Equal(vehicleId, found.VehicleId);
        Assert.Null(found.DriverId);
        Assert.NotEqual(DateTime.MinValue, found.TransactionTimestamp);
        Assert.Equal("E85", found.FuelType);
        Assert.Equal(25.00m, found.QuantityLiters);
        Assert.Null(found.PricePerLiter);
        Assert.Null(found.TotalCost);
        Assert.Null(found.OdometerKm);
        Assert.True(found.IsFullTank);
        Assert.Null(found.FuelStationName);
        Assert.Null(found.FuelStationLocation);
        Assert.Null(found.Latitude);
        Assert.Null(found.Longitude);
        Assert.Null(found.PaymentMethod);
        Assert.Null(found.ReceiptNumber);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        FuelTransactionRepository repository = new();
        FuelTransaction nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue, DateTime.Now,
            "Gasoline", 10.00m, 1.55m, 15.50m,
            20000.00m, false, "Quick Stop", "300 Hwy Dr",
            41.87840000m, -87.62970000m, "cash", "RCP-NON-001", "Emergency fill",
            DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveFuelTransaction_WhenIdExists() {
        FuelTransactionRepository repository = new();

        FuelTransaction testTransaction = new(
            0L, vehicleId, driverId, DateTime.Now,
            "Gasoline", 25.00m, 1.60m, 40.00m,
            35000.00m, false, "Mobil Station", "400 Pump St",
            29.76040000m, -95.36980000m, "fleet_card", "RCP-DEL-001", "Regular stop",
            DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testTransaction);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        FuelTransaction? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        FuelTransactionRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
