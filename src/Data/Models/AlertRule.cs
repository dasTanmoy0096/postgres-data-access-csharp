namespace Data.Models;

using DateTime = System.DateTime;

public sealed record AlertRule(
    long AlertRuleId,
    long OrganizationId,
    string RuleName,
    string RuleType,
    string RuleCategory,
    string RuleCondition,
    decimal? ThresholdValue,
    string SeverityLevel,
    string? Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
