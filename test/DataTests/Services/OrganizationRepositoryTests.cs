namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Guid = System.Guid;
using Organization = Data.Models.Organization;
using OrganizationRepository = Data.Services.OrganizationRepository;
using Task = System.Threading.Tasks.Task;

public sealed class OrganizationRepositoryTests {
    public OrganizationRepositoryTests() { }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnOrganization_WhenIdExists() {
        OrganizationRepository repository = new();
        string uniqueCode = "TEST_" + Guid.NewGuid().ToString();
        Organization testOrganization = new(
            0L, "Find Test Org", uniqueCode, "Healthcare", "GB", "Europe/London",
            "find@example.com", "555-0100", "123 Test St", "Suite 100",
            "London", "England", "SW1A 1AA",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testOrganization);

        try {
            Organization? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.OrganizationId);
            Assert.Equal("Find Test Org", found.OrganizationName);
            Assert.Equal(uniqueCode, found.OrganizationCode);
            Assert.Equal("Healthcare", found.IndustryType);
            Assert.Equal("GB", found.CountryCode);
            Assert.Equal("Europe/London", found.Timezone);
            Assert.Equal("find@example.com", found.ContactEmail);
            Assert.Equal("555-0100", found.ContactPhone);
            Assert.Equal("123 Test St", found.AddressLine1);
            Assert.Equal("Suite 100", found.AddressLine2);
            Assert.Equal("London", found.City);
            Assert.Equal("England", found.StateProvince);
            Assert.Equal("SW1A 1AA", found.PostalCode);
            Assert.True(found.IsActive);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
            Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        OrganizationRepository repository = new();
        string uniqueCode = "TEST_" + Guid.NewGuid().ToString();
        Organization testOrganization = new(
            0L, "Null Test Org", uniqueCode, null, null, "UTC",
            null, null, null, null, null, null, null,
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testOrganization);

        try {
            Organization? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.OrganizationId);
            Assert.Equal("Null Test Org", found.OrganizationName);
            Assert.Equal(uniqueCode, found.OrganizationCode);
            Assert.Null(found.IndustryType);
            Assert.Null(found.CountryCode);
            Assert.Equal("UTC", found.Timezone);
            Assert.Null(found.ContactEmail);
            Assert.Null(found.ContactPhone);
            Assert.Null(found.AddressLine1);
            Assert.Null(found.AddressLine2);
            Assert.Null(found.City);
            Assert.Null(found.StateProvince);
            Assert.Null(found.PostalCode);
            Assert.True(found.IsActive);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
            Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        OrganizationRepository repository = new();

        Organization? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        OrganizationRepository repository = new();
        string uniqueCode = "TEST_" + Guid.NewGuid().ToString();
        Organization testOrganization = new(
            0L, "FindAll Test Org", uniqueCode, "Technology", "US", "UTC",
            "findall@example.com", "+1-555-0200", "200 FindAll Blvd", "Suite 201",
            "FindAllCity", "FindAllState", "40001",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testOrganization);

        try {
            List<Organization> organizations = await repository.FindAllAsync();

            Assert.True(organizations.Count >= 1);

            bool found = false;
            foreach (Organization organization in organizations) {
                if (organization.OrganizationId == insertedId) {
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
    public async Task UpdateAsync_ShouldModifyOrganization_WhenIdExists() {
        OrganizationRepository repository = new();
        string uniqueCode = "TEST_" + Guid.NewGuid().ToString();
        Organization testOrganization = new(
            0L, "Original Name", uniqueCode, "Technology", "US", "UTC",
            "original@example.com", "+1-555-0100", "100 Original Ave", "Floor 1",
            "OriginalCity", "OriginalState", "10001",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testOrganization);

        try {
            Organization updatedOrganization = new(
                insertedId, "Updated Name", uniqueCode, "Healthcare", "GB", "Europe/London",
                "updated@example.com", "555-9999", "456 New St", "Unit 2",
                "Manchester", "England", "M1 1AA",
                false, DateTime.MinValue, DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedOrganization);
            Assert.True(updateResult);

            Organization? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal("Updated Name", found.OrganizationName);
            Assert.Equal(uniqueCode, found.OrganizationCode);
            Assert.Equal("Healthcare", found.IndustryType);
            Assert.Equal("GB", found.CountryCode);
            Assert.Equal("Europe/London", found.Timezone);
            Assert.Equal("updated@example.com", found.ContactEmail);
            Assert.Equal("555-9999", found.ContactPhone);
            Assert.Equal("456 New St", found.AddressLine1);
            Assert.Equal("Unit 2", found.AddressLine2);
            Assert.Equal("Manchester", found.City);
            Assert.Equal("England", found.StateProvince);
            Assert.Equal("M1 1AA", found.PostalCode);
            Assert.False(found.IsActive);
            Assert.Equal(insertedId, found.OrganizationId);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
            Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        OrganizationRepository repository = new();
        string uniqueCode = "TEST_" + Guid.NewGuid().ToString();
        Organization testOrganization = new(
            0L, "Original Name", uniqueCode, "Technology", "US", "UTC",
            "original@example.com", "+1-555-0100", "100 Original Ave", "Floor 1",
            "OriginalCity", "OriginalState", "10001",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testOrganization);

        try {
            Organization updatedOrganization = new(
                insertedId, "Updated Name", uniqueCode, null, null, "Europe/London",
                null, null, null, null, null, null, null,
                false, DateTime.MinValue, DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedOrganization);
            Assert.True(updateResult);

            Organization? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal("Updated Name", found.OrganizationName);
            Assert.Equal(uniqueCode, found.OrganizationCode);
            Assert.Null(found.IndustryType);
            Assert.Null(found.CountryCode);
            Assert.Equal("Europe/London", found.Timezone);
            Assert.Null(found.ContactEmail);
            Assert.Null(found.ContactPhone);
            Assert.Null(found.AddressLine1);
            Assert.Null(found.AddressLine2);
            Assert.Null(found.City);
            Assert.Null(found.StateProvince);
            Assert.Null(found.PostalCode);
            Assert.False(found.IsActive);
            Assert.Equal(insertedId, found.OrganizationId);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
            Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        OrganizationRepository repository = new();
        string uniqueCode = "TEST_" + Guid.NewGuid().ToString();
        Organization nonExistent = new(
            long.MaxValue, "Non-Existent", uniqueCode, "Technology", "US", "UTC",
            "nonexist@example.com", "+1-555-0300", "300 Missing Rd", "Unit 301",
            "GhostCity", "GhostState", "50001",
            true, DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveOrganization_WhenIdExists() {
        OrganizationRepository repository = new();
        string uniqueCode = "TEST_" + Guid.NewGuid().ToString();
        Organization testOrganization = new(
            0L, "Delete Test Org", uniqueCode, "Technology", "US", "UTC",
            "delete@example.com", "+1-555-0400", "400 Delete Dr", "Apt 401",
            "DeleteCity", "DeleteState", "60001",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testOrganization);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        Organization? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        OrganizationRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
