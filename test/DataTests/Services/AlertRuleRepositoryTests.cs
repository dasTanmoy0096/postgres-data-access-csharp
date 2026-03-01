namespace DataTests.Services;

using System.Collections.Generic;

using AlertRule = Data.Models.AlertRule;
using AlertRuleRepository = Data.Services.AlertRuleRepository;
using Assert = Xunit.Assert;
using DateTime = System.DateTime;
using Fact = Xunit.FactAttribute;
using Task = System.Threading.Tasks.Task;
using TestDataFixture = Fixtures.TestDataFixture;

public sealed class AlertRuleRepositoryTests {
    private readonly long organizationId;

    public AlertRuleRepositoryTests(TestDataFixture testDataFixture) {
        organizationId = testDataFixture.GetOrganizationId();
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnAlertRule_WhenIdExists() {
        AlertRuleRepository repository = new();
        AlertRule testRule = new(
            0L, organizationId, "Find Test Rule", "FUEL", "EFFICIENCY",
            "fuel_level < threshold", 15.0m, "MEDIUM",
            "A test alert rule",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRule);

        AlertRule? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AlertRuleId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Find Test Rule", found.RuleName);
        Assert.Equal("FUEL", found.RuleType);
        Assert.Equal("EFFICIENCY", found.RuleCategory);
        Assert.Equal("fuel_level < threshold", found.RuleCondition);
        Assert.Equal(15.0m, found.ThresholdValue);
        Assert.Equal("MEDIUM", found.SeverityLevel);
        Assert.Equal("A test alert rule", found.Description);
        Assert.True(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNullValues_ForNullableFields() {
        AlertRuleRepository repository = new();
        AlertRule testRule = new(
            0L, organizationId, "Null Test Rule", "SPEED", "SAFETY",
            "speed > threshold", null, "HIGH", null,
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRule);

        AlertRule? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AlertRuleId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Null Test Rule", found.RuleName);
        Assert.Equal("SPEED", found.RuleType);
        Assert.Equal("SAFETY", found.RuleCategory);
        Assert.Equal("speed > threshold", found.RuleCondition);
        Assert.Null(found.ThresholdValue);
        Assert.Equal("HIGH", found.SeverityLevel);
        Assert.Null(found.Description);
        Assert.True(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task FindByIdAsync_ShouldReturnNull_WhenIdDoesNotExist() {
        AlertRuleRepository repository = new();

        AlertRule? found = await repository.FindByIdAsync(long.MaxValue);

        Assert.Null(found);
    }

    [Fact]
    public async Task FindAllAsync_ShouldReturnNonEmptyList() {
        AlertRuleRepository repository = new();
        AlertRule testRule = new(
            0L, organizationId, "FindAll Test Rule", "TEMPERATURE", "MAINTENANCE",
            "temp > threshold", 85.0m, "LOW", "Temperature monitoring rule",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRule);

        List<AlertRule> alertRules = await repository.FindAllAsync();

        Assert.True(alertRules.Count >= 1);

        bool found = false;
        foreach (AlertRule alertRule in alertRules) {
            if (alertRule.AlertRuleId == insertedId) {
                found = true;
                break;
            }
        }
        Assert.True(found);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyAlertRule_WhenIdExists() {
        AlertRuleRepository repository = new();
        AlertRule testRule = new(
            0L, organizationId, "Original Rule", "SPEED", "SAFETY",
            "speed > threshold", 100.0m, "HIGH", "Original speed monitoring rule",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRule);

        AlertRule updatedRule = new(
            insertedId, organizationId, "Updated Rule", "GEOFENCE", "COMPLIANCE",
            "location outside boundary", 0.0m, "CRITICAL",
            "Updated description",
            false, DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedRule);
        Assert.True(updateResult);

        AlertRule? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AlertRuleId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Updated Rule", found.RuleName);
        Assert.Equal("GEOFENCE", found.RuleType);
        Assert.Equal("COMPLIANCE", found.RuleCategory);
        Assert.Equal("location outside boundary", found.RuleCondition);
        Assert.Equal(0.0m, found.ThresholdValue);
        Assert.Equal("CRITICAL", found.SeverityLevel);
        Assert.Equal("Updated description", found.Description);
        Assert.False(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldModifyNullValues_ForNullableFields() {
        AlertRuleRepository repository = new();
        AlertRule testRule = new(
            0L, organizationId, "Original Rule", "SPEED", "SAFETY",
            "speed > threshold", 100.0m, "HIGH", "Original speed monitoring rule",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRule);

        AlertRule updatedRule = new(
            insertedId, organizationId, "Updated Rule", "GEOFENCE", "COMPLIANCE",
            "location outside boundary", null, "CRITICAL",
            null,
            false, DateTime.MinValue, DateTime.MinValue
        );

        bool updateResult = await repository.UpdateAsync(updatedRule);
        Assert.True(updateResult);

        AlertRule? found = await repository.FindByIdAsync(insertedId);

        Assert.NotNull(found);
        Assert.Equal(insertedId, found.AlertRuleId);
        Assert.Equal(organizationId, found.OrganizationId);
        Assert.Equal("Updated Rule", found.RuleName);
        Assert.Equal("GEOFENCE", found.RuleType);
        Assert.Equal("COMPLIANCE", found.RuleCategory);
        Assert.Equal("location outside boundary", found.RuleCondition);
        Assert.Null(found.ThresholdValue);
        Assert.Equal("CRITICAL", found.SeverityLevel);
        Assert.Null(found.Description);
        Assert.False(found.IsActive);
        Assert.NotEqual(DateTime.MinValue, found.CreatedAt);
        Assert.NotEqual(DateTime.MinValue, found.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        AlertRuleRepository repository = new();
        AlertRule nonExistent = new(
            long.MaxValue, long.MaxValue, "Non-Existent", "SPEED", "SAFETY",
            "speed > 0", 50.0m, "LOW", "Non-existent rule",
            true, DateTime.MinValue, DateTime.MinValue
        );

        bool result = await repository.UpdateAsync(nonExistent);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldRemoveAlertRule_WhenIdExists() {
        AlertRuleRepository repository = new();
        AlertRule testRule = new(
            0L, organizationId, "Delete Test Rule", "SPEED", "SAFETY",
            "speed > 0", 75.0m, "LOW", "Rule to be deleted",
            true, DateTime.MinValue, DateTime.MinValue
        );

        long insertedId = await repository.InsertAsync(testRule);

        bool deleteResult = await repository.DeleteByIdAsync(insertedId);
        Assert.True(deleteResult);

        AlertRule? found = await repository.FindByIdAsync(insertedId);
        Assert.Null(found);
    }

    [Fact]
    public async Task DeleteByIdAsync_ShouldReturnFalse_WhenIdDoesNotExist() {
        AlertRuleRepository repository = new();

        bool result = await repository.DeleteByIdAsync(long.MaxValue);

        Assert.False(result);
    }
}
