namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Guid = System.Guid;
using Task = System.Threading.Tasks.Task;
using VehicleMake = Data.Models.VehicleMake;
using VehicleMakeRepository = Data.Services.VehicleMakeRepository;

public sealed class VehicleMakeRepositoryTests {
    public VehicleMakeRepositoryTests() { }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnVehicleMake_WhenIdExists() {
        VehicleMakeRepository repository = new();
        string uniqueName = "TestMake_" + Guid.NewGuid().ToString();
        VehicleMake testVehicleMake = new(
            0L, uniqueName, "Germany", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicleMake);

        try {
            VehicleMake? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.VehicleMakeId);
            Assert.Equal(uniqueName, found.MakeName);
            Assert.Equal("Germany", found.CountryOfOrigin);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        VehicleMakeRepository repository = new();
        string uniqueName = "TestMake_" + Guid.NewGuid().ToString();
        VehicleMake testVehicleMake = new(
            0L, uniqueName, null, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicleMake);

        try {
            VehicleMake? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.VehicleMakeId);
            Assert.Equal(uniqueName, found.MakeName);
            Assert.Null(found.CountryOfOrigin);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        VehicleMakeRepository repository = new();

        VehicleMake? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        VehicleMakeRepository repository = new();
        string uniqueName = "TestMake_" + Guid.NewGuid().ToString();
        VehicleMake testVehicleMake = new(
            0L, uniqueName, "USA", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicleMake);

        try {
            List<VehicleMake> vehicleMakes = await repository.FindAllAsync();

            Assert.True(vehicleMakes.Count >= 1);

            bool found = false;
            foreach (VehicleMake vehicleMake in vehicleMakes) {
                if (vehicleMake.VehicleMakeId == insertedId) {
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
    public async Task UpdateAsync_ShouldModifyVehicleMake_WhenIdExists() {
        VehicleMakeRepository repository = new();
        string uniqueName = "TestMake_" + Guid.NewGuid().ToString();
        VehicleMake testVehicleMake = new(
            0L, uniqueName, "Japan", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicleMake);

        try {
            string updatedName = "Updated_" + Guid.NewGuid().ToString();
            VehicleMake updatedVehicleMake = new(
                insertedId, updatedName, "South Korea", DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedVehicleMake);
            Assert.True(updateResult);

            VehicleMake? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(updatedName, found.MakeName);
            Assert.Equal("South Korea", found.CountryOfOrigin);
            Assert.Equal(insertedId, found.VehicleMakeId);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        VehicleMakeRepository repository = new();
        string uniqueName = "TestMake_" + Guid.NewGuid().ToString();
        VehicleMake testVehicleMake = new(
            0L, uniqueName, "Japan", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicleMake);

        try {
            string updatedName = "Updated_" + Guid.NewGuid().ToString();
            VehicleMake updatedVehicleMake = new(
                insertedId, updatedName, null, DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedVehicleMake);
            Assert.True(updateResult);

            VehicleMake? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(updatedName, found.MakeName);
            Assert.Null(found.CountryOfOrigin);
            Assert.Equal(insertedId, found.VehicleMakeId);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleMakeRepository repository = new();
        string uniqueName = "TestMake_" + Guid.NewGuid().ToString();
        VehicleMake nonExistent = new(
            long.MaxValue, uniqueName, "Germany", DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveVehicleMake_WhenIdExists() {
        VehicleMakeRepository repository = new();
        string uniqueName = "TestMake_" + Guid.NewGuid().ToString();
        VehicleMake testVehicleMake = new(
            0L, uniqueName, "USA", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testVehicleMake);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        VehicleMake? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        VehicleMakeRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
