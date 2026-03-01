namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateOnly = System.DateOnly;
using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using Driver = Models.Driver;

public sealed class DriverRepository {
    private readonly DbDataSource dataSource;

    public DriverRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(Driver driver) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO drivers" +
            " (organization_id, driver_code, first_name, last_name, date_of_birth," +
            " license_number, license_class, license_issuing_country, license_expiry_date," +
            " contact_phone, contact_email, address_line1, address_line2, city," +
            " state_province, postal_code, hire_date, termination_date, is_active," +
            " notes)" +
            " VALUES (@organization_id, @driver_code, @first_name, @last_name, @date_of_birth," +
            " @license_number, @license_class, @license_issuing_country, @license_expiry_date," +
            " @contact_phone, @contact_email, @address_line1, @address_line2, @city," +
            " @state_province, @postal_code, @hire_date, @termination_date, @is_active," +
            " @notes)" +
            " RETURNING driver_id";

        BindParameters(command, driver, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long driverId = await dataReader.GetFieldValueAsync<long>(0);
        return driverId;
    }

    public async Task<Driver?> FindByIdAsync(long driverId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT driver_id, organization_id, driver_code, first_name, last_name," +
            " date_of_birth, license_number, license_class, license_issuing_country," +
            " license_expiry_date, contact_phone, contact_email, address_line1," +
            " address_line2, city, state_province, postal_code, hire_date," +
            " termination_date, is_active, notes, created_at, updated_at" +
            " FROM drivers" +
            " WHERE driver_id = @driver_id";

        StaticUtilities.AddParameter(command, "@driver_id", driverId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        Driver driver = await MapRowAsync(dataReader);
        return driver;
    }

    public async Task<List<Driver>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT driver_id, organization_id, driver_code, first_name, last_name," +
            " date_of_birth, license_number, license_class, license_issuing_country," +
            " license_expiry_date, contact_phone, contact_email, address_line1," +
            " address_line2, city, state_province, postal_code, hire_date," +
            " termination_date, is_active, notes, created_at, updated_at" +
            " FROM drivers" +
            " ORDER BY driver_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<Driver> drivers = [];
        while (await dataReader.ReadAsync()) {
            Driver driver = await MapRowAsync(dataReader);
            drivers.Add(driver);
        }
        return drivers;
    }

    public async Task<bool> UpdateAsync(Driver driver) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE drivers" +
            " SET organization_id = @organization_id," +
            " driver_code = @driver_code," +
            " first_name = @first_name," +
            " last_name = @last_name," +
            " date_of_birth = @date_of_birth," +
            " license_number = @license_number," +
            " license_class = @license_class," +
            " license_issuing_country = @license_issuing_country," +
            " license_expiry_date = @license_expiry_date," +
            " contact_phone = @contact_phone," +
            " contact_email = @contact_email," +
            " address_line1 = @address_line1," +
            " address_line2 = @address_line2," +
            " city = @city," +
            " state_province = @state_province," +
            " postal_code = @postal_code," +
            " hire_date = @hire_date," +
            " termination_date = @termination_date," +
            " is_active = @is_active," +
            " notes = @notes," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE driver_id = @driver_id";

        BindParameters(command, driver, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long driverId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM drivers" +
            " WHERE driver_id = @driver_id";

        StaticUtilities.AddParameter(command, "@driver_id", driverId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, Driver driver, bool includeId) {
        StaticUtilities.AddParameter(command, "@organization_id", driver.OrganizationId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@driver_code", driver.DriverCode, DbType.String);
        StaticUtilities.AddParameter(command, "@first_name", driver.FirstName, DbType.String);
        StaticUtilities.AddParameter(command, "@last_name", driver.LastName, DbType.String);
        StaticUtilities.AddParameter(command, "@date_of_birth", driver.DateOfBirth, DbType.Date);
        StaticUtilities.AddParameter(command, "@license_number", driver.LicenseNumber, DbType.String);
        StaticUtilities.AddParameter(command, "@license_class", driver.LicenseClass, DbType.String);
        StaticUtilities.AddParameter(command, "@license_issuing_country", driver.LicenseIssuingCountry, DbType.String);
        StaticUtilities.AddParameter(command, "@license_expiry_date", driver.LicenseExpiryDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@contact_phone", driver.ContactPhone, DbType.String);
        StaticUtilities.AddParameter(command, "@contact_email", driver.ContactEmail, DbType.String);
        StaticUtilities.AddParameter(command, "@address_line1", driver.AddressLine1, DbType.String);
        StaticUtilities.AddParameter(command, "@address_line2", driver.AddressLine2, DbType.String);
        StaticUtilities.AddParameter(command, "@city", driver.City, DbType.String);
        StaticUtilities.AddParameter(command, "@state_province", driver.StateProvince, DbType.String);
        StaticUtilities.AddParameter(command, "@postal_code", driver.PostalCode, DbType.String);
        StaticUtilities.AddParameter(command, "@hire_date", driver.HireDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@termination_date", driver.TerminationDate, DbType.Date);
        StaticUtilities.AddParameter(command, "@is_active", driver.IsActive, DbType.Boolean);
        StaticUtilities.AddParameter(command, "@notes", driver.Notes, DbType.String);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@driver_id", driver.DriverId, DbType.Int64);
        }
    }

    private static async Task<Driver> MapRowAsync(DbDataReader dataReader) {
        Driver driver = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<DateOnly>(5),
            await dataReader.GetFieldValueAsync<string>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<string>(8),
            await dataReader.IsDBNullAsync(9) ? null : await dataReader.GetFieldValueAsync<DateOnly>(9),
            await dataReader.IsDBNullAsync(10) ? null : await dataReader.GetFieldValueAsync<string>(10),
            await dataReader.IsDBNullAsync(11) ? null : await dataReader.GetFieldValueAsync<string>(11),
            await dataReader.IsDBNullAsync(12) ? null : await dataReader.GetFieldValueAsync<string>(12),
            await dataReader.IsDBNullAsync(13) ? null : await dataReader.GetFieldValueAsync<string>(13),
            await dataReader.IsDBNullAsync(14) ? null : await dataReader.GetFieldValueAsync<string>(14),
            await dataReader.IsDBNullAsync(15) ? null : await dataReader.GetFieldValueAsync<string>(15),
            await dataReader.IsDBNullAsync(16) ? null : await dataReader.GetFieldValueAsync<string>(16),
            await dataReader.IsDBNullAsync(17) ? null : await dataReader.GetFieldValueAsync<DateOnly>(17),
            await dataReader.IsDBNullAsync(18) ? null : await dataReader.GetFieldValueAsync<DateOnly>(18),
            await dataReader.GetFieldValueAsync<bool>(19),
            await dataReader.IsDBNullAsync(20) ? null : await dataReader.GetFieldValueAsync<string>(20),
            await dataReader.GetFieldValueAsync<DateTime>(21),
            await dataReader.GetFieldValueAsync<DateTime>(22)
        );
        return driver;
    }
}
