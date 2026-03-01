namespace Data.Services;

using System.Collections.Generic;
using System.Threading.Tasks;

using DateTime = System.DateTime;
using DbCommand = System.Data.Common.DbCommand;
using DbConnection = System.Data.Common.DbConnection;
using DbDataReader = System.Data.Common.DbDataReader;
using DbDataSource = System.Data.Common.DbDataSource;
using DbType = System.Data.DbType;
using DiagnosticTroubleCode = Models.DiagnosticTroubleCode;

public sealed class DiagnosticTroubleCodeRepository {
    private readonly DbDataSource dataSource;

    public DiagnosticTroubleCodeRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(DiagnosticTroubleCode diagnosticTroubleCode) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO diagnostic_trouble_codes" +
            " (vehicle_id, dtc_code, dtc_description, dtc_severity," +
            " occurrence_timestamp, cleared_timestamp, is_active," +
            " odometer_at_occurrence_km)" +
            " VALUES (@vehicle_id, @dtc_code, @dtc_description, @dtc_severity," +
            " @occurrence_timestamp, @cleared_timestamp, @is_active," +
            " @odometer_at_occurrence_km)" +
            " RETURNING dtc_id";

        BindParameters(command, diagnosticTroubleCode, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long dtcId = await dataReader.GetFieldValueAsync<long>(0);
        return dtcId;
    }

    public async Task<DiagnosticTroubleCode?> FindByIdAsync(long dtcId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT dtc_id, vehicle_id, dtc_code, dtc_description, dtc_severity," +
            " occurrence_timestamp, cleared_timestamp, is_active," +
            " odometer_at_occurrence_km, created_at" +
            " FROM diagnostic_trouble_codes" +
            " WHERE dtc_id = @dtc_id";

        StaticUtilities.AddParameter(command, "@dtc_id", dtcId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        DiagnosticTroubleCode diagnosticTroubleCode = await MapRowAsync(dataReader);
        return diagnosticTroubleCode;
    }

    public async Task<List<DiagnosticTroubleCode>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT dtc_id, vehicle_id, dtc_code, dtc_description, dtc_severity," +
            " occurrence_timestamp, cleared_timestamp, is_active," +
            " odometer_at_occurrence_km, created_at" +
            " FROM diagnostic_trouble_codes" +
            " ORDER BY dtc_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<DiagnosticTroubleCode> diagnosticTroubleCodes = [];
        while (await dataReader.ReadAsync()) {
            DiagnosticTroubleCode diagnosticTroubleCode = await MapRowAsync(dataReader);
            diagnosticTroubleCodes.Add(diagnosticTroubleCode);
        }
        return diagnosticTroubleCodes;
    }

    public async Task<bool> UpdateAsync(DiagnosticTroubleCode diagnosticTroubleCode) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE diagnostic_trouble_codes" +
            " SET vehicle_id = @vehicle_id," +
            " dtc_code = @dtc_code," +
            " dtc_description = @dtc_description," +
            " dtc_severity = @dtc_severity," +
            " occurrence_timestamp = @occurrence_timestamp," +
            " cleared_timestamp = @cleared_timestamp," +
            " is_active = @is_active," +
            " odometer_at_occurrence_km = @odometer_at_occurrence_km" +
            " WHERE dtc_id = @dtc_id";

        BindParameters(command, diagnosticTroubleCode, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long dtcId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM diagnostic_trouble_codes" +
            " WHERE dtc_id = @dtc_id";

        StaticUtilities.AddParameter(command, "@dtc_id", dtcId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, DiagnosticTroubleCode diagnosticTroubleCode, bool includeId) {
        StaticUtilities.AddParameter(command, "@vehicle_id", diagnosticTroubleCode.VehicleId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@dtc_code", diagnosticTroubleCode.DtcCode, DbType.String);
        StaticUtilities.AddParameter(command, "@dtc_description", diagnosticTroubleCode.DtcDescription, DbType.String);
        StaticUtilities.AddParameter(command, "@dtc_severity", diagnosticTroubleCode.DtcSeverity, DbType.String);
        StaticUtilities.AddParameter(command, "@occurrence_timestamp", diagnosticTroubleCode.OccurrenceTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@cleared_timestamp", diagnosticTroubleCode.ClearedTimestamp, DbType.DateTime2);
        StaticUtilities.AddParameter(command, "@is_active", diagnosticTroubleCode.IsActive, DbType.Boolean);
        StaticUtilities.AddParameter(command, "@odometer_at_occurrence_km", diagnosticTroubleCode.OdometerAtOccurrenceKm, DbType.Decimal);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@dtc_id", diagnosticTroubleCode.DtcId, DbType.Int64);
        }
    }

    private static async Task<DiagnosticTroubleCode> MapRowAsync(DbDataReader dataReader) {
        DiagnosticTroubleCode diagnosticTroubleCode = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<string>(2),
            await dataReader.IsDBNullAsync(3) ? null : await dataReader.GetFieldValueAsync<string>(3),
            await dataReader.IsDBNullAsync(4) ? null : await dataReader.GetFieldValueAsync<string>(4),
            await dataReader.GetFieldValueAsync<DateTime>(5),
            await dataReader.IsDBNullAsync(6) ? null : await dataReader.GetFieldValueAsync<DateTime>(6),
            await dataReader.GetFieldValueAsync<bool>(7),
            await dataReader.IsDBNullAsync(8) ? null : await dataReader.GetFieldValueAsync<decimal>(8),
            await dataReader.GetFieldValueAsync<DateTime>(9)
        );
        return diagnosticTroubleCode;
    }
}
