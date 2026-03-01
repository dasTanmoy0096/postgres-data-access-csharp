namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Guid = System.Guid;
using MaintenanceType = Data.Models.MaintenanceType;
using MaintenanceTypeRepository = Data.Services.MaintenanceTypeRepository;
using Task = System.Threading.Tasks.Task;

public sealed class MaintenanceTypeRepositoryTests {
    public MaintenanceTypeRepositoryTests() { }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnMaintenanceType_WhenIdExists() {
        MaintenanceTypeRepository repository = new();
        string uniqueName = "TestMaint_" + Guid.NewGuid().ToString();
        MaintenanceType testMaintenanceType = new(
            0L, uniqueName, "Corrective", 20000, 12, 500.50m,
            "Test corrective maintenance", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testMaintenanceType);

        try {
            MaintenanceType? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.MaintenanceTypeId);
            Assert.Equal(uniqueName, found.MaintenanceTypeName);
            Assert.Equal("Corrective", found.MaintenanceCategory);
            Assert.Equal(20000, found.TypicalIntervalKm);
            Assert.Equal(12, found.TypicalIntervalMonths);
            Assert.Equal(500.50m, found.TypicalCostEstimate);
            Assert.Equal("Test corrective maintenance", found.Description);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        MaintenanceTypeRepository repository = new();
        string uniqueName = "TestMaint_" + Guid.NewGuid().ToString();
        MaintenanceType testMaintenanceType = new(
            0L, uniqueName, "Preventive", null, null, null,
            null, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testMaintenanceType);

        try {
            MaintenanceType? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.MaintenanceTypeId);
            Assert.Equal(uniqueName, found.MaintenanceTypeName);
            Assert.Equal("Preventive", found.MaintenanceCategory);
            Assert.Null(found.TypicalIntervalKm);
            Assert.Null(found.TypicalIntervalMonths);
            Assert.Null(found.TypicalCostEstimate);
            Assert.Null(found.Description);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        MaintenanceTypeRepository repository = new();

        MaintenanceType? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        MaintenanceTypeRepository repository = new();
        string uniqueName = "TestMaint_" + Guid.NewGuid().ToString();
        MaintenanceType testMaintenanceType = new(
            0L, uniqueName, "Inspection", 15000, 18, 300.00m,
            "FindAll maintenance type", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testMaintenanceType);

        try {
            List<MaintenanceType> maintenanceTypes = await repository.FindAllAsync();

            Assert.True(maintenanceTypes.Count >= 1);

            bool found = false;
            foreach (MaintenanceType maintenanceType in maintenanceTypes) {
                if (maintenanceType.MaintenanceTypeId == insertedId) {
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
    public async Task UpdateAsync_ShouldModifyMaintenanceType_WhenIdExists() {
        MaintenanceTypeRepository repository = new();
        string uniqueName = "TestMaint_" + Guid.NewGuid().ToString();
        MaintenanceType testMaintenanceType = new(
            0L, uniqueName, "Preventive", 10000, 6, 250.00m,
            "Original description", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testMaintenanceType);

        try {
            string updatedName = "Updated_" + Guid.NewGuid().ToString();
            MaintenanceType updatedMaintenanceType = new(
                insertedId, updatedName, "Corrective", 30000, 24, 1500.75m,
                "Updated description", DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedMaintenanceType);
            Assert.True(updateResult);

            MaintenanceType? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.MaintenanceTypeId);
            Assert.Equal(updatedName, found.MaintenanceTypeName);
            Assert.Equal("Corrective", found.MaintenanceCategory);
            Assert.Equal(30000, found.TypicalIntervalKm);
            Assert.Equal(24, found.TypicalIntervalMonths);
            Assert.Equal(1500.75m, found.TypicalCostEstimate);
            Assert.Equal("Updated description", found.Description);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        MaintenanceTypeRepository repository = new();
        string uniqueName = "TestMaint_" + Guid.NewGuid().ToString();
        MaintenanceType testMaintenanceType = new(
            0L, uniqueName, "Preventive", 10000, 6, 250.00m,
            "Original description", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testMaintenanceType);

        try {
            string updatedName = "Updated_" + Guid.NewGuid().ToString();
            MaintenanceType updatedMaintenanceType = new(
                insertedId, updatedName, "Corrective", null, null, null,
                null, DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedMaintenanceType);
            Assert.True(updateResult);

            MaintenanceType? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.MaintenanceTypeId);
            Assert.Equal(updatedName, found.MaintenanceTypeName);
            Assert.Equal("Corrective", found.MaintenanceCategory);
            Assert.Null(found.TypicalIntervalKm);
            Assert.Null(found.TypicalIntervalMonths);
            Assert.Null(found.TypicalCostEstimate);
            Assert.Null(found.Description);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        MaintenanceTypeRepository repository = new();
        string uniqueName = "TestMaint_" + Guid.NewGuid().ToString();
        MaintenanceType nonExistent = new(
            long.MaxValue, uniqueName, "Preventive", 5000, 6, 100.00m,
            "Non-existent maintenance type", DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveMaintenanceType_WhenIdExists() {
        MaintenanceTypeRepository repository = new();
        string uniqueName = "TestMaint_" + Guid.NewGuid().ToString();
        MaintenanceType testMaintenanceType = new(
            0L, uniqueName, "Preventive", 5000, 3, 100.00m,
            "Delete test", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testMaintenanceType);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        MaintenanceType? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        MaintenanceTypeRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
