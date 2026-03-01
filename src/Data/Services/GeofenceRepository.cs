namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using Geofence = Models.Geofence;

public sealed class GeofenceRepository {
    private readonly DbDataSource dataSource;

    public GeofenceRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(Geofence geofence) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO geofences" +
            " (organization_id, geofence_name, geofence_type, center_latitude," +
            " center_longitude, radius_meters, polygon_coordinates, description, is_active)" +
            " VALUES (@organization_id, @geofence_name, @geofence_type, @center_latitude," +
            " @center_longitude, @radius_meters, @polygon_coordinates, @description, @is_active)" +
            " RETURNING geofence_id";

        BindParameters(command, geofence, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long geofenceId = await dataReader.GetFieldValueAsync<long>(0);
        return geofenceId;
    }

    public async Task<Geofence?> FindByIdAsync(long geofenceId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT geofence_id, organization_id, geofence_name, geofence_type," +
            " center_latitude, center_longitude, radius_meters, polygon_coordinates," +
            " description, is_active, created_at, updated_at" +
            " FROM geofences" +
            " WHERE geofence_id = @geofence_id";

        StaticUtilities.AddParameter(command, "@geofence_id", geofenceId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        Geofence geofence = await MapRowAsync(dataReader);
        return geofence;
    }

    public async Task<List<Geofence>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT geofence_id, organization_id, geofence_name, geofence_type," +
            " center_latitude, center_longitude, radius_meters, polygon_coordinates," +
            " description, is_active, created_at, updated_at" +
            " FROM geofences" +
            " ORDER BY geofence_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<Geofence> geofences = [];
        while (await dataReader.ReadAsync()) {
            Geofence geofence = await MapRowAsync(dataReader);
            geofences.Add(geofence);
        }
        return geofences;
    }

    public async Task<bool> UpdateAsync(Geofence geofence) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE geofences" +
            " SET organization_id = @organization_id," +
            " geofence_name = @geofence_name," +
            " geofence_type = @geofence_type," +
            " center_latitude = @center_latitude," +
            " center_longitude = @center_longitude," +
            " radius_meters = @radius_meters," +
            " polygon_coordinates = @polygon_coordinates," +
            " description = @description," +
            " is_active = @is_active," +
            " updated_at = CURRENT_TIMESTAMP AT TIME ZONE 'UTC'" +
            " WHERE geofence_id = @geofence_id";

        BindParameters(command, geofence, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long geofenceId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM geofences" +
            " WHERE geofence_id = @geofence_id";

        StaticUtilities.AddParameter(command, "@geofence_id", geofenceId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, Geofence geofence, bool includeId) {
        StaticUtilities.AddParameter(command, "@organization_id", geofence.OrganizationId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@geofence_name", geofence.GeofenceName, DbType.String);
        StaticUtilities.AddParameter(command, "@geofence_type", geofence.GeofenceType, DbType.String);
        StaticUtilities.AddParameter(command, "@center_latitude", geofence.CenterLatitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@center_longitude", geofence.CenterLongitude, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@radius_meters", geofence.RadiusMeters, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@polygon_coordinates", geofence.PolygonCoordinates, DbType.String);
        StaticUtilities.AddParameter(command, "@description", geofence.Description, DbType.String);
        StaticUtilities.AddParameter(command, "@is_active", geofence.IsActive, DbType.Boolean);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@geofence_id", geofence.GeofenceId, DbType.Int64);
        }
    }

    private static async Task<Geofence> MapRowAsync(DbDataReader dataReader) {
        Geofence geofence = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<decimal>(4),
            await dataReader.IsDBNullAsync(5) ? null : await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.IsDBNullAsync(7) ? null : await dataReader.GetFieldValueAsync<string>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<string>(8),
            await dataReader.GetFieldValueAsync<bool>(9),
            await dataReader.GetFieldValueAsync<DateTime>(10),
            await dataReader.GetFieldValueAsync<DateTime>(11)
        );
        return geofence;
    }
}
