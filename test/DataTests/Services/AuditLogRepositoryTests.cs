namespace DataTests.Services;

using System.Collections.Generic;

using Assert = Xunit.Assert;
using AuditLog = Data.Models.AuditLog;
using AuditLogRepository = Data.Services.AuditLogRepository;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class AuditLogRepositoryTests {
    private readonly long userId;

    public AuditLogRepositoryTests(TestDataFixture testDataFixture) {
        userId = testDataFixture.GetSystemUserId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnAuditLog_WhenIdExists() {
        AuditLogRepository repository = new();
        AuditLog testAuditLog = new(
            0L, userId, "CREATE", new DateTime(2026, 2, 1, 14, 0, 0),
            "Organization", 1L, "Created new organization",
            "{\"org\": \"None\"}", "{\"name\": \"Test\"}", "192.168.1.1", "TestBrowser/1.0",
            "success", "No issues", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAuditLog);

        try {
            AuditLog? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.AuditLogId);
            Assert.Equal(userId, found.UserId);
            Assert.Equal("CREATE", found.ActionType);
            Assert.Equal(new DateTime(2026, 2, 1, 14, 0, 0), found.ActionTimestamp);
            Assert.Equal("Organization", found.EntityType);
            Assert.Equal(1L, found.EntityId);
            Assert.Equal("Created new organization", found.ActionDescription);
            Assert.Equal("{\"org\": \"None\"}", found.OldValues);
            Assert.Equal("{\"name\": \"Test\"}", found.NewValues);
            Assert.Equal("192.168.1.1", found.IpAddress);
            Assert.Equal("TestBrowser/1.0", found.UserAgent);
            Assert.Equal("success", found.Status);
            Assert.Equal("No issues", found.ErrorMessage);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        AuditLogRepository repository = new();
        AuditLog testAuditLog = new(
            0L, null, "LOGIN", new DateTime(2026, 2, 1, 14, 0, 0),
            null, null, null, null, null, null, null,
            "success", null, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAuditLog);

        try {
            AuditLog? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.AuditLogId);
            Assert.Null(found.UserId);
            Assert.Equal("LOGIN", found.ActionType);
            Assert.Equal(new DateTime(2026, 2, 1, 14, 0, 0), found.ActionTimestamp);
            Assert.Null(found.EntityType);
            Assert.Null(found.EntityId);
            Assert.Null(found.ActionDescription);
            Assert.Null(found.OldValues);
            Assert.Null(found.NewValues);
            Assert.Null(found.IpAddress);
            Assert.Null(found.UserAgent);
            Assert.Equal("success", found.Status);
            Assert.Null(found.ErrorMessage);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        AuditLogRepository repository = new();

        AuditLog? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        AuditLogRepository repository = new();
        AuditLog testAuditLog = new(
            0L, userId, "LOGIN", new DateTime(2026, 2, 1, 14, 0, 0),
            "SystemUser", 1L, "User session started", "{\"session\": \"inactive\"}", "{\"session\": \"active\"}", "10.0.0.50", "TestAgent/2.0",
            "success", "No errors encountered", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAuditLog);

        try {
            List<AuditLog> auditLogs = await repository.FindAllAsync();

            Assert.True(auditLogs.Count >= 1);

            bool found = false;
            foreach (AuditLog auditLog in auditLogs) {
                if (auditLog.AuditLogId == insertedId) {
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
    public async Task UpdateAsync_ShouldModifyAuditLog_WhenIdExists() {
        AuditLogRepository repository = new();
        AuditLog testAuditLog = new(
            0L, userId, "LOGIN", new DateTime(2026, 2, 1, 14, 0, 0),
            "SystemUser", 1L, "User authenticated", "{\"session\": \"started\"}", "{\"session\": \"ended\"}", "172.16.0.1", "TestClient/1.0",
            "success", "No issues", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAuditLog);

        try {
            AuditLog updatedAuditLog = new(
                insertedId, userId, "UPDATE", new DateTime(2026, 2, 1, 15, 0, 0),
                "Fleet", 2L, "Updated fleet details",
                "{\"name\": \"Old\"}", "{\"name\": \"New\"}", "10.0.0.1", "UpdatedBrowser/2.0",
                "completed", "No errors", DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedAuditLog);
            Assert.True(updateResult);

            AuditLog? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal("UPDATE", found.ActionType);
            Assert.Equal(new DateTime(2026, 2, 1, 15, 0, 0), found.ActionTimestamp);
            Assert.Equal("Fleet", found.EntityType);
            Assert.Equal(2L, found.EntityId);
            Assert.Equal("Updated fleet details", found.ActionDescription);
            Assert.Equal("{\"name\": \"Old\"}", found.OldValues);
            Assert.Equal("{\"name\": \"New\"}", found.NewValues);
            Assert.Equal("10.0.0.1", found.IpAddress);
            Assert.Equal("UpdatedBrowser/2.0", found.UserAgent);
            Assert.Equal("completed", found.Status);
            Assert.Equal("No errors", found.ErrorMessage);
            Assert.Equal(insertedId, found.AuditLogId);
            Assert.Equal(userId, found.UserId);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        AuditLogRepository repository = new();
        AuditLog testAuditLog = new(
            0L, userId, "LOGIN", new DateTime(2026, 2, 1, 14, 0, 0),
            "SystemUser", 1L, "User authenticated", "{\"session\": \"started\"}", "{\"session\": \"ended\"}", "172.16.0.1", "TestClient/1.0",
            "success", "No issues", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAuditLog);

        try {
            AuditLog updatedAuditLog = new(
                insertedId, null, "DELETE", new DateTime(2026, 2, 1, 16, 0, 0),
                null, null, null, null, null, null, null,
                "failed", null, DateTime.MinValue
            );

            bool updateResult = await repository.UpdateAsync(updatedAuditLog);
            Assert.True(updateResult);

            AuditLog? found = await repository.FindByIdAsync(insertedId);

            Assert.NotNull(found);
            Assert.Equal(insertedId, found.AuditLogId);
            Assert.Null(found.UserId);
            Assert.Equal("DELETE", found.ActionType);
            Assert.Equal(new DateTime(2026, 2, 1, 16, 0, 0), found.ActionTimestamp);
            Assert.Null(found.EntityType);
            Assert.Null(found.EntityId);
            Assert.Null(found.ActionDescription);
            Assert.Null(found.OldValues);
            Assert.Null(found.NewValues);
            Assert.Null(found.IpAddress);
            Assert.Null(found.UserAgent);
            Assert.Equal("failed", found.Status);
            Assert.Null(found.ErrorMessage);
            Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        }
        finally {
            await repository.DeleteByIdAsync(insertedId);
        }
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        AuditLogRepository repository = new();
        AuditLog nonExistent = new(
            long.MaxValue, userId, "UPDATE", new DateTime(2026, 1, 1, 0, 0, 0),
            "Fleet", 999L, "Attempted fleet update", "{\"name\": \"OldFleet\"}", "{\"name\": \"NewFleet\"}", "10.0.0.1", "TestBrowser/1.0",
            "success", "No errors encountered", DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveAuditLog_WhenIdExists() {
        AuditLogRepository repository = new();
        AuditLog testAuditLog = new(
            0L, userId, "LOGIN", new DateTime(2026, 2, 1, 14, 0, 0),
            "SystemUser", 1L, "User login recorded", "{\"status\": \"offline\"}", "{\"status\": \"online\"}", "192.168.0.1", "DeleteTestAgent/1.0",
            "success", "No errors encountered", DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testAuditLog);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        AuditLog? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        AuditLogRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
