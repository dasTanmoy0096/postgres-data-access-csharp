namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using Driver = Data.Models.Driver;
using DriverRepository = Data.Services.DriverRepository;
using Fact = Xunit.FactAttribute;
using Guid = System.Guid;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class DriverRepositoryTests {
    private readonly long organizationId;

    public DriverRepositoryTests(TestDataFixture testDataFixture) {
        organizationId = testDataFixture.GetOrganizationId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnDriver_WhenIdExists() {
        DriverRepository repository = new();
        string uniqueDriverCode = "TEST_" + Guid.NewGuid().ToString();
        Driver testDriver = new(
            0L, organizationId, uniqueDriverCode, "Jane", "Smith",
            new DateOnly(1990, 5, 15), "LIC-002", "Class A", "US",
            new DateOnly(2028, 12, 31), "555-0200", "jane@example.com",
            "123 Main St", "Apt 4B", "New York",
            "NY", "10001", new DateOnly(2020, 1, 15), new DateOnly(2026, 8, 31),
            true, "Experienced driver", DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDriver);

        Driver? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.DriverId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal(uniqueDriverCode, found.DriverCode);
        Assert.Equal("Jane", found.FirstName);
        Assert.Equal("Smith", found.LastName);
        Assert.Equal(new DateOnly(1990, 5, 15), found.DateOfBirth);
        Assert.Equal("LIC-002", found.LicenseNumber);
        Assert.Equal("Class A", found.LicenseClass);
        Assert.Equal("US", found.LicenseIssuingCountry);
        Assert.Equal(new DateOnly(2028, 12, 31), found.LicenseExpiryDate);
        Assert.Equal("555-0200", found.ContactPhone);
        Assert.Equal("jane@example.com", found.ContactEmail);
        Assert.Equal("123 Main St", found.AddressLine1);
        Assert.Equal("Apt 4B", found.AddressLine2);
        Assert.Equal("New York", found.City);
        Assert.Equal("NY", found.StateProvince);
        Assert.Equal("10001", found.PostalCode);
        Assert.Equal(new DateOnly(2020, 1, 15), found.HireDate);
        Assert.Equal(new DateOnly(2026, 8, 31), found.TerminationDate);
        Assert.True(found.IsActive);
        Assert.Equal("Experienced driver", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        DriverRepository repository = new();
        string uniqueDriverCode = "TEST_" + Guid.NewGuid().ToString();
        Driver testDriver = new(
            0L, organizationId, uniqueDriverCode, "NullTest", "Driver",
            null, "LIC-NULL-001", null, null, null,
            null, null, null, null, null,
            null, null, null, null,
            true, null, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDriver);

        Driver? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.DriverId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal(uniqueDriverCode, found.DriverCode);
        Assert.Equal("NullTest", found.FirstName);
        Assert.Equal("Driver", found.LastName);
        Assert.Null(found.DateOfBirth);
        Assert.Equal("LIC-NULL-001", found.LicenseNumber);
        Assert.Null(found.LicenseClass);
        Assert.Null(found.LicenseIssuingCountry);
        Assert.Null(found.LicenseExpiryDate);
        Assert.Null(found.ContactPhone);
        Assert.Null(found.ContactEmail);
        Assert.Null(found.AddressLine1);
        Assert.Null(found.AddressLine2);
        Assert.Null(found.City);
        Assert.Null(found.StateProvince);
        Assert.Null(found.PostalCode);
        Assert.Null(found.HireDate);
        Assert.Null(found.TerminationDate);
        Assert.True(found.IsActive);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        DriverRepository repository = new();

        Driver? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        DriverRepository repository = new();
        string uniqueDriverCode = "TEST_" + Guid.NewGuid().ToString();
        Driver testDriver = new(
            0L, organizationId, uniqueDriverCode, "Bob", "Jones",
            new DateOnly(1988, 7, 10), "LIC-003", "Class C", "US",
            new DateOnly(2027, 12, 31), "+1-555-0200", "findall@example.com",
            "200 FindAll St", "Unit 2", "FindAllCity",
            "FindAllState", "40001", new DateOnly(2019, 6, 15), new DateOnly(2026, 9, 30),
            true, "FindAll test driver", DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDriver);

        List<Driver> drivers = await repository.FindAllAsync();

        Assert.True(drivers.Count >= 1);

        bool found = false;
        foreach (Driver driver in drivers) {
            if (driver.DriverId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyDriver_WhenIdExists() {
        DriverRepository repository = new();
        string uniqueDriverCode = "TEST_" + Guid.NewGuid().ToString();
        Driver testDriver = new(
            0L, organizationId, uniqueDriverCode, "Original", "Name",
            new DateOnly(1980, 6, 15), "LIC-004", "Class C", "US", new DateOnly(2027, 12, 31),
            "+1-555-0500", "original@example.com", "789 Original Ave", "Suite 100", "OriginalCity",
            "OriginalState", "70001", new DateOnly(2018, 3, 15), new DateOnly(2025, 12, 31),
            true, "Original notes", DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDriver);

        Driver updatedDriver = new(
            insertedId, organizationId, uniqueDriverCode, "Updated", "Person",
            new DateOnly(1985, 3, 20), "LIC-004-UPD", "Class B", "GB",
            new DateOnly(2030, 6, 30), "555-9999", "updated@example.com",
            "456 New St", "Floor 2", "London",
            "England", "SW1A 1AA", new DateOnly(2019, 6, 1),
            new DateOnly(2026, 1, 31),
            false, "Updated notes", DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedDriver);
        Assert.True(updateResult);

        Driver? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.DriverId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal(uniqueDriverCode, found.DriverCode);
        Assert.Equal("Updated", found.FirstName);
        Assert.Equal("Person", found.LastName);
        Assert.Equal(new DateOnly(1985, 3, 20), found.DateOfBirth);
        Assert.Equal("LIC-004-UPD", found.LicenseNumber);
        Assert.Equal("Class B", found.LicenseClass);
        Assert.Equal("GB", found.LicenseIssuingCountry);
        Assert.Equal(new DateOnly(2030, 6, 30), found.LicenseExpiryDate);
        Assert.Equal("555-9999", found.ContactPhone);
        Assert.Equal("updated@example.com", found.ContactEmail);
        Assert.Equal("456 New St", found.AddressLine1);
        Assert.Equal("Floor 2", found.AddressLine2);
        Assert.Equal("London", found.City);
        Assert.Equal("England", found.StateProvince);
        Assert.Equal("SW1A 1AA", found.PostalCode);
        Assert.Equal(new DateOnly(2019, 6, 1), found.HireDate);
        Assert.Equal(new DateOnly(2026, 1, 31), found.TerminationDate);
        Assert.False(found.IsActive);
        Assert.Equal("Updated notes", found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        DriverRepository repository = new();
        string uniqueDriverCode = "TEST_" + Guid.NewGuid().ToString();
        Driver testDriver = new(
            0L, organizationId, uniqueDriverCode, "Original", "Name",
            new DateOnly(1980, 6, 15), "LIC-004", "Class C", "US", new DateOnly(2027, 12, 31),
            "+1-555-0500", "original@example.com", "789 Original Ave", "Suite 100", "OriginalCity",
            "OriginalState", "70001", new DateOnly(2018, 3, 15), new DateOnly(2025, 12, 31),
            true, "Original notes", DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDriver);

        Driver updatedDriver = new(
            insertedId, organizationId, uniqueDriverCode, "Updated", "Person",
            null, "LIC-004-UPD", null, null,
            null, null, null,
            null, null, null,
            null, null, null,
            null,
            false, null, DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedDriver);
        Assert.True(updateResult);

        Driver? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.DriverId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal(uniqueDriverCode, found.DriverCode);
        Assert.Equal("Updated", found.FirstName);
        Assert.Equal("Person", found.LastName);
        Assert.Null(found.DateOfBirth);
        Assert.Equal("LIC-004-UPD", found.LicenseNumber);
        Assert.Null(found.LicenseClass);
        Assert.Null(found.LicenseIssuingCountry);
        Assert.Null(found.LicenseExpiryDate);
        Assert.Null(found.ContactPhone);
        Assert.Null(found.ContactEmail);
        Assert.Null(found.AddressLine1);
        Assert.Null(found.AddressLine2);
        Assert.Null(found.City);
        Assert.Null(found.StateProvince);
        Assert.Null(found.PostalCode);
        Assert.Null(found.HireDate);
        Assert.Null(found.TerminationDate);
        Assert.False(found.IsActive);
        Assert.Null(found.Notes);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DriverRepository repository = new();
        string uniqueDriverCode = "TEST_" + Guid.NewGuid().ToString();
        Driver nonExistent = new(
            long.MaxValue, long.MaxValue, uniqueDriverCode, "Non", "Existent",
            new DateOnly(1992, 11, 5), "LIC-999", "Class A", "GB",
            new DateOnly(2030, 3, 31), "+1-555-0300", "nonexist@example.com",
            "300 Ghost Ln", "Suite 3", "GhostCity",
            "GhostState", "50001", new DateOnly(2022, 9, 1), new DateOnly(2026, 11, 30),
            true, "Non-existent driver", DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveDriver_WhenIdExists() {
        DriverRepository repository = new();
        string uniqueDriverCode = "TEST_" + Guid.NewGuid().ToString();
        Driver testDriver = new(
            0L, organizationId, uniqueDriverCode, "Delete", "Test",
            new DateOnly(1995, 1, 25), "LIC-005", "Class C", "US",
            new DateOnly(2028, 6, 30), "+1-555-0400", "delete@example.com",
            "400 Delete Ave", "Rm 4", "DeleteCity",
            "DeleteState", "60001", new DateOnly(2020, 12, 1), new DateOnly(2026, 7, 15),
            true, "Delete test driver", DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testDriver);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        Driver? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        DriverRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
