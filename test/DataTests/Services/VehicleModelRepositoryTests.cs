namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Guid = System.Guid;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;
using VehicleModel = Data.Models.VehicleModel;
using VehicleModelRepository = Data.Services.VehicleModelRepository;

public sealed class VehicleModelRepositoryTests {
    private readonly long vehicleMakeId;

    public VehicleModelRepositoryTests(TestDataFixture testDataFixture) {
        vehicleMakeId = testDataFixture.GetVehicleMakeId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnVehicleModel_WhenIdExists() {
        VehicleModelRepository repository = new();
        string uniqueModelName = "TestModel_" + Guid.NewGuid().ToString();
        VehicleModel testModel = new(
            0L, vehicleMakeId, uniqueModelName, 2024, "SUV",
            "Diesel", 3.00m, "Manual", "AWD", 7,
            1.20m, 2500.00m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testModel);

        try {
            VehicleModel? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.VehicleModelId);
            Assert.Equal(vehicleMakeId, found.VehicleMakeId);
            Assert.Equal(uniqueModelName, found.ModelName);
            Assert.Equal(2024, found.ModelYear);
            Assert.Equal("SUV", found.VehicleType);
            Assert.Equal("Diesel", found.FuelType);
            Assert.Equal(3.00m, found.EngineCapacityLiters);
            Assert.Equal("Manual", found.TransmissionType);
            Assert.Equal("AWD", found.Drivetrain);
            Assert.Equal(7, found.SeatingCapacity);
            Assert.Equal(1.20m, found.CargoCapacityCubicMeters);
            Assert.Equal(2500.00m, found.GrossVehicleWeightKg);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        VehicleModelRepository repository = new();
        string uniqueModelName = "TestModel_" + Guid.NewGuid().ToString();
        VehicleModel testModel = new(
            0L, vehicleMakeId, uniqueModelName, 2025, "Sedan",
            null, null, null, null, null,
            null, null, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testModel);

        try {
            VehicleModel? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.VehicleModelId);
            Assert.Equal(vehicleMakeId, found.VehicleMakeId);
            Assert.Equal(uniqueModelName, found.ModelName);
            Assert.Equal(2025, found.ModelYear);
            Assert.Equal("Sedan", found.VehicleType);
            Assert.Null(found.FuelType);
            Assert.Null(found.EngineCapacityLiters);
            Assert.Null(found.TransmissionType);
            Assert.Null(found.Drivetrain);
            Assert.Null(found.SeatingCapacity);
            Assert.Null(found.CargoCapacityCubicMeters);
            Assert.Null(found.GrossVehicleWeightKg);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        VehicleModelRepository repository = new();

        VehicleModel? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        VehicleModelRepository repository = new();
        string uniqueModelName = "TestModel_" + Guid.NewGuid().ToString();
        VehicleModel testModel = new(
            0L, vehicleMakeId, uniqueModelName, 2025, "Truck",
            "Diesel", 3.50m, "Automatic", "RWD", 3,
            2.00m, 3500.00m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testModel);

        try {
            List<VehicleModel> vehicleModels = await repository.FindAllAsync();

            Assert.True(vehicleModels.Count >= 1);

            bool found = false;
            foreach (VehicleModel vehicleModel in vehicleModels) {
                if (vehicleModel.VehicleModelId == insertedId) {
                    found = true;
                    break;
                }
            }
            Assert.True(found);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyVehicleModel_WhenIdExists() {
        VehicleModelRepository repository = new();
        string uniqueModelName = "TestModel_" + Guid.NewGuid().ToString();
        VehicleModel testModel = new(
            0L, vehicleMakeId, uniqueModelName, 2025, "Sedan",
            "Gasoline", 2.00m, "Automatic", "FWD", 5,
            0.50m, 1500.00m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testModel);

        try {
            string updatedModelName = "Updated_" + Guid.NewGuid().ToString();
            VehicleModel updatedModel = new(
                insertedId, vehicleMakeId, updatedModelName, 2026, "SUV",
                "Electric", 2.50m, "CVT", "AWD", 7,
                1.50m, 2200.00m, DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedModel);
            Assert.True(updateResult);

            VehicleModel? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(updatedModelName, found.ModelName);
            Assert.Equal(2026, found.ModelYear);
            Assert.Equal("SUV", found.VehicleType);
            Assert.Equal("Electric", found.FuelType);
            Assert.Equal(2.50m, found.EngineCapacityLiters);
            Assert.Equal("CVT", found.TransmissionType);
            Assert.Equal("AWD", found.Drivetrain);
            Assert.Equal(7, found.SeatingCapacity);
            Assert.Equal(1.50m, found.CargoCapacityCubicMeters);
            Assert.Equal(2200.00m, found.GrossVehicleWeightKg);
            Assert.Equal(insertedId, found.VehicleModelId);
            Assert.Equal(vehicleMakeId, found.VehicleMakeId);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        VehicleModelRepository repository = new();
        string uniqueModelName = "TestModel_" + Guid.NewGuid().ToString();
        VehicleModel testModel = new(
            0L, vehicleMakeId, uniqueModelName, 2025, "Sedan",
            "Gasoline", 2.00m, "Automatic", "FWD", 5,
            0.50m, 1500.00m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testModel);

        try {
            string updatedModelName = "Updated_" + Guid.NewGuid().ToString();
            VehicleModel updatedModel = new(
                insertedId, vehicleMakeId, updatedModelName, 2026, "SUV",
                null, null, null, null, null,
                null, null, DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedModel);
            Assert.True(updateResult);

            VehicleModel? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(updatedModelName, found.ModelName);
            Assert.Equal(2026, found.ModelYear);
            Assert.Equal("SUV", found.VehicleType);
            Assert.Null(found.FuelType);
            Assert.Null(found.EngineCapacityLiters);
            Assert.Null(found.TransmissionType);
            Assert.Null(found.Drivetrain);
            Assert.Null(found.SeatingCapacity);
            Assert.Null(found.CargoCapacityCubicMeters);
            Assert.Null(found.GrossVehicleWeightKg);
            Assert.Equal(insertedId, found.VehicleModelId);
            Assert.Equal(vehicleMakeId, found.VehicleMakeId);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleModelRepository repository = new();
        string uniqueModelName = "TestModel_" + Guid.NewGuid().ToString();
        VehicleModel nonExistent = new(
            long.MaxValue, long.MaxValue, uniqueModelName, 2025, "Sedan",
            "Gasoline", 2.00m, "Manual", "FWD", 5,
            0.50m, 1500.00m, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveVehicleModel_WhenIdExists() {
        VehicleModelRepository repository = new();
        string uniqueModelName = "TestModel_" + Guid.NewGuid().ToString();
        VehicleModel testModel = new(
            0L, vehicleMakeId, uniqueModelName, 2025, "Van",
            "Gasoline", 2.50m, "Automatic", "FWD", 8,
            3.00m, 2800.00m, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testModel);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        VehicleModel? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleModelRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
