namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using AlertRule = Models.AlertRule;
using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;

public sealed class AlertRuleRepository {
    private readonly DbDataSource dataSource;

    public AlertRuleRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(AlertRule alertRule) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO alert_rules" +
            " (organization_id, rule_name, rule_type, rule_category, rule_condition," +
            " threshold_value, severity_level, description, is_active)" +
            " VALUES (@organization_id, @rule_name, @rule_type, @rule_category, @rule_condition," +
            " @threshold_value, @severity_level, @description, @is_active)" +
            " RETURNING alert_rule_id";

        BindParameters(command, alertRule, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long alertRuleId = await dataReader.GetFieldValueAsync<long>(0);
        return alertRuleId;
    }

    public async Task<AlertRule?> FindByIdAsync(long alertRuleId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT alert_rule_id, organization_id, rule_name, rule_type, rule_category," +
            " rule_condition, threshold_value, severity_level, description, is_active," +
            " created_at, updated_at" +
            " FROM alert_rules" +
            " WHERE alert_rule_id = @alert_rule_id";

        StaticUtilities.AddParameter(command, "@alert_rule_id", alertRuleId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        AlertRule alertRule = await MapRowAsync(dataReader);
        return alertRule;
    }

    public async Task<List<AlertRule>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT alert_rule_id, organization_id, rule_name, rule_type, rule_category," +
            " rule_condition, threshold_value, severity_level, description, is_active," +
            " created_at, updated_at" +
            " FROM alert_rules" +
            " ORDER BY alert_rule_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<AlertRule> alertRules = [];
        while (await dataReader.ReadAsync()) {
            AlertRule alertRule = await MapRowAsync(dataReader);
            alertRules.Add(alertRule);
        }
        return alertRules;
    }

    public async Task<bool> UpdateAsync(AlertRule alertRule) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE alert_rules" +
            " SET organization_id = @organization_id," +
            " rule_name = @rule_name," +
            " rule_type = @rule_type," +
            " rule_category = @rule_category," +
            " rule_condition = @rule_condition," +
            " threshold_value = @threshold_value," +
            " severity_level = @severity_level," +
            " description = @description," +
            " is_active = @is_active," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE alert_rule_id = @alert_rule_id";

        BindParameters(command, alertRule, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long alertRuleId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM alert_rules" +
            " WHERE alert_rule_id = @alert_rule_id";

        StaticUtilities.AddParameter(command, "@alert_rule_id", alertRuleId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, AlertRule alertRule, bool includeId) {
        StaticUtilities.AddParameter(command, "@organization_id", alertRule.OrganizationId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@rule_name", alertRule.RuleName, DbType.String);
        StaticUtilities.AddParameter(command, "@rule_type", alertRule.RuleType, DbType.String);
        StaticUtilities.AddParameter(command, "@rule_category", alertRule.RuleCategory, DbType.String);
        StaticUtilities.AddParameter(command, "@rule_condition", alertRule.RuleCondition, DbType.String);
        StaticUtilities.AddParameter(command, "@threshold_value", alertRule.ThresholdValue, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@severity_level", alertRule.SeverityLevel, DbType.String);
        StaticUtilities.AddParameter(command, "@description", alertRule.Description, DbType.String);
        StaticUtilities.AddParameter(command, "@is_active", alertRule.IsActive, DbType.Boolean);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@alert_rule_id", alertRule.AlertRuleId, DbType.Int64);
        }
    }

    private static async Task<AlertRule> MapRowAsync(DbDataReader dataReader) {
        AlertRule alertRule = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<string>(8),
            await dataReader.GetFieldValueAsync<bool>(9),
            await dataReader.GetFieldValueAsync<DateTime>(10),
            await dataReader.GetFieldValueAsync<DateTime>(11)
        );
        return alertRule;
    }
}
