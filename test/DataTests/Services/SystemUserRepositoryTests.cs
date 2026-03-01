namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Guid = System.Guid;
using SystemUser = Data.Models.SystemUser;
using SystemUserRepository = Data.Services.SystemUserRepository;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class SystemUserRepositoryTests {
    private readonly long organizationId;

    public SystemUserRepositoryTests(TestDataFixture testDataFixture) {
        organizationId = testDataFixture.GetOrganizationId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnSystemUser_WhenIdExists() {
        SystemUserRepository repository = new();
        string uniqueUsername = "test_" + Guid.NewGuid().ToString();
        string uniqueEmail = uniqueUsername + "@example.com";
        SystemUser testUser = new(
            0L, organizationId, uniqueUsername, uniqueEmail, "hashed_password_456",
            "Jane", "Smith", "OPERATOR", "555-0100",
            true, new DateTime(2025, 7, 20, 14, 30, 0), 0, new DateTime(2025, 8, 1, 0, 0, 0), new DateTime(2025, 7, 15, 9, 0, 0),
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testUser);

        SystemUser? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.UserId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal(uniqueUsername, found.Username);
        Assert.Equal(uniqueEmail, found.Email);
        Assert.Equal("hashed_password_456", found.PasswordHash);
        Assert.Equal("Jane", found.FirstName);
        Assert.Equal("Smith", found.LastName);
        Assert.Equal("OPERATOR", found.Role);
        Assert.Equal("555-0100", found.ContactPhone);
        Assert.True(found.IsActive);
        Assert.Equal(new DateTime(2025, 7, 20, 14, 30, 0), found.LastLoginTimestamp);
        Assert.Equal(0, found.FailedLoginAttempts);
        Assert.Equal(new DateTime(2025, 8, 1, 0, 0, 0), found.AccountLockedUntil);
        Assert.Equal(new DateTime(2025, 7, 15, 9, 0, 0), found.PasswordLastChanged);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        SystemUserRepository repository = new();
        string uniqueUsername = "test_" + Guid.NewGuid().ToString();
        string uniqueEmail = uniqueUsername + "@example.com";
        SystemUser testUser = new(
            0L, organizationId, uniqueUsername, uniqueEmail, "hashed_password_null",
            "NullTest", "User", "VIEWER", null,
            true, null, 0, null, null,
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testUser);

        SystemUser? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.UserId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal(uniqueUsername, found.Username);
        Assert.Equal(uniqueEmail, found.Email);
        Assert.Equal("hashed_password_null", found.PasswordHash);
        Assert.Equal("NullTest", found.FirstName);
        Assert.Equal("User", found.LastName);
        Assert.Equal("VIEWER", found.Role);
        Assert.Null(found.ContactPhone);
        Assert.True(found.IsActive);
        Assert.Null(found.LastLoginTimestamp);
        Assert.Equal(0, found.FailedLoginAttempts);
        Assert.Null(found.AccountLockedUntil);
        Assert.Null(found.PasswordLastChanged);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        SystemUserRepository repository = new();

        SystemUser? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        SystemUserRepository repository = new();
        string uniqueUsername = "test_" + Guid.NewGuid().ToString();
        string uniqueEmail = uniqueUsername + "@example.com";
        SystemUser testUser = new(
            0L, organizationId, uniqueUsername, uniqueEmail, "hashed_password_789",
            "Bob", "Jones", "VIEWER", "555-0003",
            true, new DateTime(2025, 3, 10, 14, 0, 0), 0, new DateTime(2025, 3, 5, 0, 0, 0), new DateTime(2025, 3, 1, 9, 0, 0),
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testUser);

        List<SystemUser> systemUsers = await repository.FindAllAsync();

        Assert.True(systemUsers.Count >= 1);

        bool found = false;
        foreach (SystemUser systemUser in systemUsers) {
            if (systemUser.UserId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifySystemUser_WhenIdExists() {
        SystemUserRepository repository = new();
        string uniqueUsername = "test_" + Guid.NewGuid().ToString();
        string uniqueEmail = uniqueUsername + "@example.com";
        SystemUser testUser = new(
            0L, organizationId, uniqueUsername, uniqueEmail, "hashed_password_original",
            "Original", "User", "VIEWER", "555-0300",
            true, new DateTime(2025, 8, 10, 16, 0, 0), 0, new DateTime(2025, 9, 1, 0, 0, 0), new DateTime(2025, 8, 5, 12, 0, 0),
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testUser);

        string updatedUsername = "updated_" + Guid.NewGuid().ToString();
        string updatedEmail = updatedUsername + "@example.com";
        SystemUser updatedUser = new(
            insertedId, organizationId, updatedUsername, updatedEmail, "hashed_password_updated",
            "Updated", "Person", "ADMIN", "555-9999",
            false, new DateTime(2025, 9, 15, 18, 0, 0), 3, new DateTime(2025, 10, 1, 0, 0, 0), new DateTime(2025, 9, 10, 14, 0, 0),
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedUser);
        Assert.True(updateResult);

        SystemUser? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(updatedUsername, found.Username);
        Assert.Equal(updatedEmail, found.Email);
        Assert.Equal("hashed_password_updated", found.PasswordHash);
        Assert.Equal("Updated", found.FirstName);
        Assert.Equal("Person", found.LastName);
        Assert.Equal("ADMIN", found.Role);
        Assert.Equal("555-9999", found.ContactPhone);
        Assert.False(found.IsActive);
        Assert.Equal(3, found.FailedLoginAttempts);
        Assert.Equal(insertedId, found.UserId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal(new DateTime(2025, 9, 15, 18, 0, 0), found.LastLoginTimestamp);
        Assert.Equal(new DateTime(2025, 10, 1, 0, 0, 0), found.AccountLockedUntil);
        Assert.Equal(new DateTime(2025, 9, 10, 14, 0, 0), found.PasswordLastChanged);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        SystemUserRepository repository = new();
        string uniqueUsername = "test_" + Guid.NewGuid().ToString();
        string uniqueEmail = uniqueUsername + "@example.com";
        SystemUser testUser = new(
            0L, organizationId, uniqueUsername, uniqueEmail, "hashed_password_original",
            "Original", "User", "VIEWER", "555-0300",
            true, new DateTime(2025, 8, 10, 16, 0, 0), 0, new DateTime(2025, 9, 1, 0, 0, 0), new DateTime(2025, 8, 5, 12, 0, 0),
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testUser);

        string updatedUsername = "updated_" + Guid.NewGuid().ToString();
        string updatedEmail = updatedUsername + "@example.com";
        SystemUser updatedUser = new(
            insertedId, organizationId, updatedUsername, updatedEmail, "hashed_password_updated_null",
            "NullUpdated", "NullPerson", "OPERATOR", null,
            false, null, 5, null, null,
            DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedUser);
        Assert.True(updateResult);

        SystemUser? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(updatedUsername, found.Username);
        Assert.Equal(updatedEmail, found.Email);
        Assert.Equal("hashed_password_updated_null", found.PasswordHash);
        Assert.Equal("NullUpdated", found.FirstName);
        Assert.Equal("NullPerson", found.LastName);
        Assert.Equal("OPERATOR", found.Role);
        Assert.Null(found.ContactPhone);
        Assert.False(found.IsActive);
        Assert.Null(found.LastLoginTimestamp);
        Assert.Equal(5, found.FailedLoginAttempts);
        Assert.Null(found.AccountLockedUntil);
        Assert.Null(found.PasswordLastChanged);
        Assert.Equal(insertedId, found.UserId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        SystemUserRepository repository = new();
        string uniqueUsername = "test_" + Guid.NewGuid().ToString();
        string uniqueEmail = uniqueUsername + "@example.com";
        SystemUser nonExistent = new(
            long.MaxValue, long.MaxValue, uniqueUsername, uniqueEmail,
            "hashed_password", "Non", "Existent", "VIEWER", "555-0004",
            true, new DateTime(2025, 1, 20, 16, 45, 0), 0, new DateTime(2025, 2, 1, 0, 0, 0), new DateTime(2025, 1, 10, 12, 0, 0),
            DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveSystemUser_WhenIdExists() {
        SystemUserRepository repository = new();
        string uniqueUsername = "test_" + Guid.NewGuid().ToString();
        string uniqueEmail = uniqueUsername + "@example.com";
        SystemUser testUser = new(
            0L, organizationId, uniqueUsername, uniqueEmail, "hashed_password_del",
            "Delete", "Test", "VIEWER", "555-0005",
            true, new DateTime(2025, 5, 5, 11, 15, 0), 0, new DateTime(2025, 5, 10, 0, 0, 0), new DateTime(2025, 5, 1, 7, 30, 0),
            DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testUser);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        SystemUser? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        SystemUserRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
