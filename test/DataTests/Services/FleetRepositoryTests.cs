namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Fleet = Data.Models.Fleet;
using FleetRepository = Data.Services.FleetRepository;
using Guid = System.Guid;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class FleetRepositoryTests {
    private readonly long organizationId;

    public FleetRepositoryTests(TestDataFixture testDataFixture) {
        organizationId = testDataFixture.GetOrganizationId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnFleet_WhenIdExists() {
        FleetRepository repository = new();
        string uniqueFleetCode = "TEST_" + Guid.NewGuid().ToString();
        Fleet testFleet = new(
            0L, organizationId, "Find Test Fleet", uniqueFleetCode, "Logistics",
            "A test fleet", "John Manager", "john@example.com", "555-0100",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFleet);

        Fleet? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FleetId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Find Test Fleet", found.FleetName);
        Assert.Equal(uniqueFleetCode, found.FleetCode);
        Assert.Equal("Logistics", found.FleetType);
        Assert.Equal("A test fleet", found.Description);
        Assert.Equal("John Manager", found.ManagerName);
        Assert.Equal("john@example.com", found.ManagerEmail);
        Assert.Equal("555-0100", found.ManagerPhone);
        Assert.True(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        FleetRepository repository = new();
        string uniqueFleetCode = "TEST_" + Guid.NewGuid().ToString();
        Fleet testFleet = new(
            0L, organizationId, "Null Test Fleet", uniqueFleetCode, null, null,
            null, null, null,
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFleet);

        Fleet? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.FleetId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Null Test Fleet", found.FleetName);
        Assert.Equal(uniqueFleetCode, found.FleetCode);
        Assert.Null(found.FleetType);
        Assert.Null(found.Description);
        Assert.Null(found.ManagerName);
        Assert.Null(found.ManagerEmail);
        Assert.Null(found.ManagerPhone);
        Assert.True(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        FleetRepository repository = new();

        Fleet? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        FleetRepository repository = new();
        string uniqueFleetCode = "TEST_" + Guid.NewGuid().ToString();
        Fleet testFleet = new(
            0L, organizationId, "FindAll Test Fleet", uniqueFleetCode,
            "Transport", "Test fleet for FindAll",
            "FindAll Manager", "findall@example.com", "+1-555-0300",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFleet);

        List<Fleet> fleets = await repository.FindAllAsync();

        Assert.True(fleets.Count >= 1);

        bool found = false;
        foreach (Fleet fleet in fleets) {
            if (fleet.FleetId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyFleet_WhenIdExists() {
        FleetRepository repository = new();
        string uniqueFleetCode = "TEST_" + Guid.NewGuid().ToString();
        Fleet testFleet = new(
            0L, organizationId, "Original Fleet", uniqueFleetCode, "Delivery", "Original description",
            "Original Manager", "original@example.com", "+1-555-0200",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFleet);

        Fleet updatedFleet = new(
            insertedId, organizationId, "Updated Fleet", uniqueFleetCode, "Logistics",
            "Updated description", "Jane Manager", "jane@example.com", "555-9999",
            false, DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedFleet);
        Assert.True(updateResult);

        Fleet? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal("Updated Fleet", found.FleetName);
        Assert.Equal(uniqueFleetCode, found.FleetCode);
        Assert.Equal("Logistics", found.FleetType);
        Assert.Equal("Updated description", found.Description);
        Assert.Equal("Jane Manager", found.ManagerName);
        Assert.Equal("jane@example.com", found.ManagerEmail);
        Assert.Equal("555-9999", found.ManagerPhone);
        Assert.False(found.IsActive);
        Assert.Equal(insertedId, found.FleetId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        FleetRepository repository = new();
        string uniqueFleetCode = "TEST_" + Guid.NewGuid().ToString();
        Fleet testFleet = new(
            0L, organizationId, "Original Fleet", uniqueFleetCode, "Delivery", "Original description",
            "Original Manager", "original@example.com", "+1-555-0200",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFleet);

        Fleet updatedFleet = new(
            insertedId, organizationId, "Updated Fleet", uniqueFleetCode, null,
            null, null, null, null,
            false, DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedFleet);
        Assert.True(updateResult);

        Fleet? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal("Updated Fleet", found.FleetName);
        Assert.Equal(uniqueFleetCode, found.FleetCode);
        Assert.Null(found.FleetType);
        Assert.Null(found.Description);
        Assert.Null(found.ManagerName);
        Assert.Null(found.ManagerEmail);
        Assert.Null(found.ManagerPhone);
        Assert.False(found.IsActive);
        Assert.Equal(insertedId, found.FleetId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        FleetRepository repository = new();
        string uniqueFleetCode = "TEST_" + Guid.NewGuid().ToString();
        Fleet nonExistent = new(
            long.MaxValue, long.MaxValue, "Non-Existent", uniqueFleetCode,
            "Logistics", "Non-existent fleet",
            "Ghost Manager", "ghost@example.com", "+1-555-0400",
            true, DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveFleet_WhenIdExists() {
        FleetRepository repository = new();
        string uniqueFleetCode = "TEST_" + Guid.NewGuid().ToString();
        Fleet testFleet = new(
            0L, organizationId, "Delete Test Fleet", uniqueFleetCode,
            "Delivery", "Fleet to be deleted",
            "Delete Manager", "delete@example.com", "+1-555-0500",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testFleet);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        Fleet? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        FleetRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
