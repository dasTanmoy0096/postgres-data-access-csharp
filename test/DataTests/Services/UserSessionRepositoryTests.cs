namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Guid = System.Guid;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;
using UserSession = Data.Models.UserSession;
using UserSessionRepository = Data.Services.UserSessionRepository;

public sealed class UserSessionRepositoryTests {
    private readonly long userId;

    public UserSessionRepositoryTests(TestDataFixture testDataFixture) {
        userId = testDataFixture.GetSystemUserId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnUserSession_WhenIdExists() {
        UserSessionRepository repository = new();
        string uniqueToken = Guid.NewGuid().ToString();
        DateTime logoutTimestamp = new(2026, 1, 15, 17, 45, 0);
        UserSession testSession = new(
            0L, userId, uniqueToken, new DateTime(2026, 1, 15, 10, 30, 0),
            logoutTimestamp, "192.168.1.1", "TestBrowser/1.0",
            true, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        UserSession? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.SessionId);
        Assert.Equal(userId, found.UserId);
        Assert.Equal(uniqueToken, found.SessionToken);
        Assert.Equal(new DateTime(2026, 1, 15, 10, 30, 0), found.LoginTimestamp);
        Assert.Equal(logoutTimestamp, found.LogoutTimestamp);
        Assert.Equal("192.168.1.1", found.IpAddress);
        Assert.Equal("TestBrowser/1.0", found.UserAgent);
        Assert.True(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        UserSessionRepository repository = new();
        string uniqueToken = Guid.NewGuid().ToString();
        UserSession testSession = new(
            0L, userId, uniqueToken, new DateTime(2026, 1, 15, 10, 30, 0),
            null, null, null,
            true, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        UserSession? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.SessionId);
        Assert.Equal(userId, found.UserId);
        Assert.Equal(uniqueToken, found.SessionToken);
        Assert.Equal(new DateTime(2026, 1, 15, 10, 30, 0), found.LoginTimestamp);
        Assert.Null(found.LogoutTimestamp);
        Assert.Null(found.IpAddress);
        Assert.Null(found.UserAgent);
        Assert.True(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        UserSessionRepository repository = new();

        UserSession? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        UserSessionRepository repository = new();
        string uniqueToken = Guid.NewGuid().ToString();
        UserSession testSession = new(
            0L, userId, uniqueToken, new DateTime(2026, 1, 15, 10, 30, 0),
            new DateTime(2026, 1, 15, 17, 45, 0), "192.168.1.1", "TestBrowser/1.0",
            false, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        List<UserSession> userSessions = await repository.FindAllAsync();

        Assert.True(userSessions.Count >= 1);

        bool found = false;
        foreach (UserSession userSession in userSessions) {
            if (userSession.SessionId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyUserSession_WhenIdExists() {
        UserSessionRepository repository = new();
        string uniqueToken = Guid.NewGuid().ToString();
        UserSession testSession = new(
            0L, userId, uniqueToken, new DateTime(2026, 1, 15, 10, 30, 0),
            new DateTime(2026, 1, 15, 16, 0, 0), "192.168.1.1", "TestBrowser/1.0",
            true, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        UserSession updatedSession = new(
            insertedId, userId, uniqueToken, new DateTime(2026, 1, 15, 10, 30, 0),
            new DateTime(2026, 1, 15, 18, 0, 0), "10.0.0.1", "UpdatedBrowser/2.0",
            false, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedSession);
        Assert.True(updateResult);

        UserSession? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(uniqueToken, found.SessionToken);
        Assert.Equal(new DateTime(2026, 1, 15, 10, 30, 0), found.LoginTimestamp);
        Assert.Equal(new DateTime(2026, 1, 15, 18, 0, 0), found.LogoutTimestamp);
        Assert.Equal("10.0.0.1", found.IpAddress);
        Assert.Equal("UpdatedBrowser/2.0", found.UserAgent);
        Assert.False(found.IsActive);
        Assert.Equal(insertedId, found.SessionId);
        Assert.Equal(userId, found.UserId);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        UserSessionRepository repository = new();
        string uniqueToken = Guid.NewGuid().ToString();
        UserSession testSession = new(
            0L, userId, uniqueToken, new DateTime(2026, 1, 15, 10, 30, 0),
            new DateTime(2026, 1, 15, 16, 0, 0), "192.168.1.1", "TestBrowser/1.0",
            true, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        UserSession updatedSession = new(
            insertedId, userId, uniqueToken, new DateTime(2026, 1, 15, 10, 30, 0),
            null, null, null,
            false, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedSession);
        Assert.True(updateResult);

        UserSession? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(uniqueToken, found.SessionToken);
        Assert.Equal(new DateTime(2026, 1, 15, 10, 30, 0), found.LoginTimestamp);
        Assert.Null(found.LogoutTimestamp);
        Assert.Null(found.IpAddress);
        Assert.Null(found.UserAgent);
        Assert.False(found.IsActive);
        Assert.Equal(insertedId, found.SessionId);
        Assert.Equal(userId, found.UserId);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        UserSessionRepository repository = new();
        string uniqueToken = Guid.NewGuid().ToString();
        UserSession nonExistent = new(
            long.MaxValue, long.MaxValue, uniqueToken, new DateTime(2026, 1, 1, 0, 0, 0),
            new DateTime(2026, 1, 1, 8, 0, 0), "10.0.0.50", "TestAgent/3.0",
            false, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveUserSession_WhenIdExists() {
        UserSessionRepository repository = new();
        string uniqueToken = Guid.NewGuid().ToString();
        UserSession testSession = new(
            0L, userId, uniqueToken, new DateTime(2026, 1, 15, 10, 30, 0),
            new DateTime(2026, 1, 15, 16, 0, 0), "192.168.1.1", "TestBrowser/1.0",
            false, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testSession);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        UserSession? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        UserSessionRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
