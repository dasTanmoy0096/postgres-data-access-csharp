namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using Organization = Models.Organization;

public sealed class OrganizationRepository {
    private readonly DbDataSource dataSource;

    public OrganizationRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(Organization organization) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO organizations" +
            " (organization_name, organization_code, industry_type, country_code, timezone," +
            " contact_email, contact_phone, address_line1, address_line2, city," +
            " state_province, postal_code, is_active)" +
            " VALUES (@organization_name, @organization_code, @industry_type, @country_code, @timezone," +
            " @contact_email, @contact_phone, @address_line1, @address_line2, @city," +
            " @state_province, @postal_code, @is_active)" +
            " RETURNING organization_id";

        BindParameters(command, organization, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long organizationId = await dataReader.GetFieldValueAsync<long>(0);
        return organizationId;
    }

    public async Task<Organization?> FindByIdAsync(long organizationId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT organization_id, organization_name, organization_code, industry_type," +
            " country_code, timezone, contact_email, contact_phone, address_line1," +
            " address_line2, city, state_province, postal_code, is_active," +
            " created_at, updated_at" +
            " FROM organizations" +
            " WHERE organization_id = @organization_id";

        StaticUtilities.AddParameter(command, "@organization_id", organizationId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        Organization organization = await MapRowAsync(dataReader);
        return organization;
    }

    public async Task<List<Organization>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT organization_id, organization_name, organization_code, industry_type," +
            " country_code, timezone, contact_email, contact_phone, address_line1," +
            " address_line2, city, state_province, postal_code, is_active," +
            " created_at, updated_at" +
            " FROM organizations" +
            " ORDER BY organization_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<Organization> organizations = [];
        while (await dataReader.ReadAsync()) {
            Organization organization = await MapRowAsync(dataReader);
            organizations.Add(organization);
        }
        return organizations;
    }

    public async Task<bool> UpdateAsync(Organization organization) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE organizations" +
            " SET organization_name = @organization_name," +
            " organization_code = @organization_code," +
            " industry_type = @industry_type," +
            " country_code = @country_code," +
            " timezone = @timezone," +
            " contact_email = @contact_email," +
            " contact_phone = @contact_phone," +
            " address_line1 = @address_line1," +
            " address_line2 = @address_line2," +
            " city = @city," +
            " state_province = @state_province," +
            " postal_code = @postal_code," +
            " is_active = @is_active," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE organization_id = @organization_id";

        BindParameters(command, organization, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long organizationId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM organizations" +
            " WHERE organization_id = @organization_id";

        StaticUtilities.AddParameter(command, "@organization_id", organizationId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, Organization organization, bool includeId) {
        StaticUtilities.AddParameter(command, "@organization_name", organization.OrganizationName, DbType.String);
        StaticUtilities.AddParameter(command, "@organization_code", organization.OrganizationCode, DbType.String);
        StaticUtilities.AddParameter(command, "@industry_type", organization.IndustryType, DbType.String);
        StaticUtilities.AddParameter(command, "@country_code", organization.CountryCode, DbType.StringFixedLength);
        StaticUtilities.AddParameter(command, "@timezone", organization.Timezone, DbType.String);
        StaticUtilities.AddParameter(command, "@contact_email", organization.ContactEmail, DbType.String);
        StaticUtilities.AddParameter(command, "@contact_phone", organization.ContactPhone, DbType.String);
        StaticUtilities.AddParameter(command, "@address_line1", organization.AddressLine1, DbType.String);
        StaticUtilities.AddParameter(command, "@address_line2", organization.AddressLine2, DbType.String);
        StaticUtilities.AddParameter(command, "@city", organization.City, DbType.String);
        StaticUtilities.AddParameter(command, "@state_province", organization.StateProvince, DbType.String);
        StaticUtilities.AddParameter(command, "@postal_code", organization.PostalCode, DbType.String);
        StaticUtilities.AddParameter(command, "@is_active", organization.IsActive, DbType.Boolean);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@organization_id", organization.OrganizationId, DbType.Int64);
        }
    }

    private static async Task<Organization> MapRowAsync(DbDataReader dataReader) {
        Organization organization = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<string>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.GetFieldValueAsync<string>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<string>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<string>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<string>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<string>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<string>(12),
            await dataReader.GetFieldValueAsync<bool>(13),
            await dataReader.GetFieldValueAsync<DateTime>(14),
            await dataReader.GetFieldValueAsync<DateTime>(15)
        );
        return organization;
    }
}
