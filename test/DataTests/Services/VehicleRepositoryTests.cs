namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Guid = System.Guid;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;
using Vehicle = Data.Models.Vehicle;
using VehicleRepository = Data.Services.VehicleRepository;

public sealed class VehicleRepositoryTests {
    private readonly long fleetId;
    private readonly long vehicleModelId;

    public VehicleRepositoryTests(TestDataFixture testDataFixture) {
        fleetId = testDataFixture.GetFleetId();
        vehicleModelId = testDataFixture.GetVehicleModelId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnVehicle_WhenIdExists() {
        VehicleRepository repository = new();
        string uniqueVin = Guid.NewGuid().ToString().Replace("-", "")[..17];
        Vehicle testVehicle = new(
            0L, fleetId, vehicleModelId, uniqueVin, "ABC-1234", "REG-001", "USA",
            new DateOnly(2026, 12, 31), new DateOnly(2024, 6, 15),
            35000.00m, 15000.50m, 500.25m, 65.00m, 80.00m,
            "Blue", "active", true, new DateOnly(2029, 6, 15), "Fleet downsizing", "Test vehicle notes",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicle);

        Vehicle? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.VehicleId);
        Assert.Equal(fleetId, found.FleetId);
        Assert.Equal(vehicleModelId, found.VehicleModelId);
        Assert.Equal(uniqueVin, found.VehicleIdentificationNumber);
        Assert.Equal("ABC-1234", found.LicensePlate);
        Assert.Equal("REG-001", found.RegistrationNumber);
        Assert.Equal("USA", found.RegistrationCountry);
        Assert.Equal(new DateOnly(2026, 12, 31), found.RegistrationExpiryDate);
        Assert.Equal(new DateOnly(2024, 6, 15), found.PurchaseDate);
        Assert.Equal(35000.00m, found.PurchasePrice);
        Assert.Equal(15000.50m, found.CurrentOdometerKm);
        Assert.Equal(500.25m, found.CurrentEngineHours);
        Assert.Equal(65.00m, found.FuelTankCapacityLiters);
        Assert.Equal(80.00m, found.BatteryCapacityKwh);
        Assert.Equal("Blue", found.Color);
        Assert.Equal("active", found.Status);
        Assert.True(found.IsActive);
        Assert.Equal(new DateOnly(2029, 6, 15), found.DecommissionDate);
        Assert.Equal("Fleet downsizing", found.DecommissionReason);
        Assert.Equal("Test vehicle notes", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        VehicleRepository repository = new();
        string uniqueVin = Guid.NewGuid().ToString().Replace("-", "")[..17];
        Vehicle testVehicle = new(
            0L, fleetId, vehicleModelId, uniqueVin, null, null, null,
            null, null,
            null, 0.00m, 0.00m, null, null,
            null, "active", true, null, null, null,
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicle);

        Vehicle? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.VehicleId);
        Assert.Equal(fleetId, found.FleetId);
        Assert.Equal(vehicleModelId, found.VehicleModelId);
        Assert.Equal(uniqueVin, found.VehicleIdentificationNumber);
        Assert.Null(found.LicensePlate);
        Assert.Null(found.RegistrationNumber);
        Assert.Null(found.RegistrationCountry);
        Assert.Null(found.RegistrationExpiryDate);
        Assert.Null(found.PurchaseDate);
        Assert.Null(found.PurchasePrice);
        Assert.Equal(0.00m, found.CurrentOdometerKm);
        Assert.Equal(0.00m, found.CurrentEngineHours);
        Assert.Null(found.FuelTankCapacityLiters);
        Assert.Null(found.BatteryCapacityKwh);
        Assert.Null(found.Color);
        Assert.Equal("active", found.Status);
        Assert.True(found.IsActive);
        Assert.Null(found.DecommissionDate);
        Assert.Null(found.DecommissionReason);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        VehicleRepository repository = new();

        Vehicle? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        VehicleRepository repository = new();
        string uniqueVin = Guid.NewGuid().ToString().Replace("-", "")[..17];
        Vehicle testVehicle = new(
            0L, fleetId, vehicleModelId, uniqueVin, "FA-5678", "REG-FA-002", "Canada",
            new DateOnly(2027, 6, 30), new DateOnly(2024, 11, 5),
            32000.00m, 0.00m, 0.00m, 60.00m, 62.50m, "Silver",
            "active", true, new DateOnly(2029, 9, 30), "Mileage limit reached", "FindAll test vehicle",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicle);

        List<Vehicle> vehicles = await repository.FindAllAsync();

        Assert.True(vehicles.Count >= 1);

        bool found = false;
        foreach (Vehicle vehicle in vehicles) {
            if (vehicle.VehicleId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyVehicle_WhenIdExists() {
        VehicleRepository repository = new();
        string uniqueVin = Guid.NewGuid().ToString().Replace("-", "")[..17];
        Vehicle testVehicle = new(
            0L, fleetId, vehicleModelId, uniqueVin, "ABC-1234", "REG-001", "USA",
            new DateOnly(2026, 12, 31), new DateOnly(2024, 6, 15),
            35000.00m, 15000.50m, 500.25m, 65.00m, 85.00m,
            "Blue", "active", true, new DateOnly(2029, 3, 31), "Initial retirement plan", "Test vehicle notes",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicle);

        Vehicle updatedVehicle = new(
            insertedId, fleetId, vehicleModelId, uniqueVin, "XYZ-9876", "REG-999", "Germany",
            new DateOnly(2027, 6, 30), new DateOnly(2023, 1, 1),
            42000.00m, 25000.00m, 1000.50m, 70.00m, 60.00m,
            "Red", "maintenance", false, new DateOnly(2028, 1, 1), "End of life", "Updated notes",
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedVehicle);
        Assert.True(updateResult);

        Vehicle? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.VehicleId);
        Assert.Equal(fleetId, found.FleetId);
        Assert.Equal(vehicleModelId, found.VehicleModelId);
        Assert.Equal(uniqueVin, found.VehicleIdentificationNumber);
        Assert.Equal("XYZ-9876", found.LicensePlate);
        Assert.Equal("REG-999", found.RegistrationNumber);
        Assert.Equal("Germany", found.RegistrationCountry);
        Assert.Equal(new DateOnly(2027, 6, 30), found.RegistrationExpiryDate);
        Assert.Equal(new DateOnly(2023, 1, 1), found.PurchaseDate);
        Assert.Equal(42000.00m, found.PurchasePrice);
        Assert.Equal(25000.00m, found.CurrentOdometerKm);
        Assert.Equal(1000.50m, found.CurrentEngineHours);
        Assert.Equal(70.00m, found.FuelTankCapacityLiters);
        Assert.Equal(60.00m, found.BatteryCapacityKwh);
        Assert.Equal("Red", found.Color);
        Assert.Equal("maintenance", found.Status);
        Assert.False(found.IsActive);
        Assert.Equal(new DateOnly(2028, 1, 1), found.DecommissionDate);
        Assert.Equal("End of life", found.DecommissionReason);
        Assert.Equal("Updated notes", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        VehicleRepository repository = new();
        string uniqueVin = Guid.NewGuid().ToString().Replace("-", "")[..17];
        Vehicle testVehicle = new(
            0L, fleetId, vehicleModelId, uniqueVin, "ABC-1234", "REG-001", "USA",
            new DateOnly(2026, 12, 31), new DateOnly(2024, 6, 15),
            35000.00m, 15000.50m, 500.25m, 65.00m, 85.00m,
            "Blue", "active", true, new DateOnly(2029, 3, 31), "Initial retirement plan", "Test vehicle notes",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicle);

        Vehicle updatedVehicle = new(
            insertedId, fleetId, vehicleModelId, uniqueVin, null, null, null,
            null, null,
            null, 30000.00m, 800.00m, null, null,
            null, "maintenance", false, null, null, null,
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedVehicle);
        Assert.True(updateResult);

        Vehicle? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.VehicleId);
        Assert.Equal(fleetId, found.FleetId);
        Assert.Equal(vehicleModelId, found.VehicleModelId);
        Assert.Equal(uniqueVin, found.VehicleIdentificationNumber);
        Assert.Null(found.LicensePlate);
        Assert.Null(found.RegistrationNumber);
        Assert.Null(found.RegistrationCountry);
        Assert.Null(found.RegistrationExpiryDate);
        Assert.Null(found.PurchaseDate);
        Assert.Null(found.PurchasePrice);
        Assert.Equal(30000.00m, found.CurrentOdometerKm);
        Assert.Equal(800.00m, found.CurrentEngineHours);
        Assert.Null(found.FuelTankCapacityLiters);
        Assert.Null(found.BatteryCapacityKwh);
        Assert.Null(found.Color);
        Assert.Equal("maintenance", found.Status);
        Assert.False(found.IsActive);
        Assert.Null(found.DecommissionDate);
        Assert.Null(found.DecommissionReason);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleRepository repository = new();
        string uniqueVin = Guid.NewGuid().ToString().Replace("-", "")[..17];
        Vehicle nonExistent = new(
            long.MaxValue, long.MaxValue, long.MaxValue, uniqueVin, "NE-0000", "REG-NE-999", "Germany",
            new DateOnly(2028, 1, 1), new DateOnly(2023, 5, 20),
            45000.00m, 0.00m, 0.00m, 50.00m, 55.00m, "Black",
            "active", true, new DateOnly(2029, 8, 15), "Excess inventory", "Non-existent vehicle",
            DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveVehicle_WhenIdExists() {
        VehicleRepository repository = new();
        string uniqueVin = Guid.NewGuid().ToString().Replace("-", "")[..17];
        Vehicle testVehicle = new(
            0L, fleetId, vehicleModelId, uniqueVin, "DEL-4321", "REG-DEL-003", "UK",
            new DateOnly(2027, 9, 15), new DateOnly(2025, 3, 1),
            30000.00m, 0.00m, 0.00m, 58.00m, 70.00m, "Green",
            "active", true, new DateOnly(2029, 11, 30), "End of service", "Vehicle to be deleted",
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicle);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        Vehicle? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
