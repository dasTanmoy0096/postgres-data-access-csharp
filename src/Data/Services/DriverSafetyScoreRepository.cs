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
using DriverSafetyScore = Models.DriverSafetyScore;

public sealed class DriverSafetyScoreRepository {
    private readonly DbDataSource dataSource;

    public DriverSafetyScoreRepository() {
        dataSource = StaticUtilities.GetDataSource();
    }

    public async Task<long> InsertAsync(DriverSafetyScore driverSafetyScore) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO driver_safety_scores" +
            " (driver_id, evaluation_period_start, evaluation_period_end, total_trips," +
            " total_distance_km, total_duration_hours, harsh_acceleration_count," +
            " harsh_braking_count, harsh_cornering_count, speeding_count, idling_minutes," +
            " overall_score, acceleration_score, braking_score, cornering_score," +
            " speeding_score, efficiency_score)" +
            " VALUES (@driver_id, @evaluation_period_start, @evaluation_period_end, @total_trips," +
            " @total_distance_km, @total_duration_hours, @harsh_acceleration_count," +
            " @harsh_braking_count, @harsh_cornering_count, @speeding_count, @idling_minutes," +
            " @overall_score, @acceleration_score, @braking_score, @cornering_score," +
            " @speeding_score, @efficiency_score)" +
            " RETURNING safety_score_id";

        BindParameters(command, driverSafetyScore, false);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        await dataReader.ReadAsync();
        long safetyScoreId = await dataReader.GetFieldValueAsync<long>(0);
        return safetyScoreId;
    }

    public async Task<DriverSafetyScore?> FindByIdAsync(long safetyScoreId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT safety_score_id, driver_id, evaluation_period_start, evaluation_period_end," +
            " total_trips, total_distance_km, total_duration_hours, harsh_acceleration_count," +
            " harsh_braking_count, harsh_cornering_count, speeding_count, idling_minutes," +
            " overall_score, acceleration_score, braking_score, cornering_score," +
            " speeding_score, efficiency_score, created_at" +
            " FROM driver_safety_scores" +
            " WHERE safety_score_id = @safety_score_id";

        StaticUtilities.AddParameter(command, "@safety_score_id", safetyScoreId, DbType.Int64);

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        bool hasRow = await dataReader.ReadAsync();
        if (!hasRow) {
            return null;
        }

        DriverSafetyScore driverSafetyScore = await MapRowAsync(dataReader);
        return driverSafetyScore;
    }

    public async Task<List<DriverSafetyScore>> FindAllAsync() {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "SELECT safety_score_id, driver_id, evaluation_period_start, evaluation_period_end," +
            " total_trips, total_distance_km, total_duration_hours, harsh_acceleration_count," +
            " harsh_braking_count, harsh_cornering_count, speeding_count, idling_minutes," +
            " overall_score, acceleration_score, braking_score, cornering_score," +
            " speeding_score, efficiency_score, created_at" +
            " FROM driver_safety_scores" +
            " ORDER BY safety_score_id";

        await using DbDataReader dataReader = await command.ExecuteReaderAsync();
        List<DriverSafetyScore> driverSafetyScores = [];
        while (await dataReader.ReadAsync()) {
            DriverSafetyScore driverSafetyScore = await MapRowAsync(dataReader);
            driverSafetyScores.Add(driverSafetyScore);
        }
        return driverSafetyScores;
    }

    public async Task<bool> UpdateAsync(DriverSafetyScore driverSafetyScore) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "UPDATE driver_safety_scores" +
            " SET driver_id = @driver_id," +
            " evaluation_period_start = @evaluation_period_start," +
            " evaluation_period_end = @evaluation_period_end," +
            " total_trips = @total_trips," +
            " total_distance_km = @total_distance_km," +
            " total_duration_hours = @total_duration_hours," +
            " harsh_acceleration_count = @harsh_acceleration_count," +
            " harsh_braking_count = @harsh_braking_count," +
            " harsh_cornering_count = @harsh_cornering_count," +
            " speeding_count = @speeding_count," +
            " idling_minutes = @idling_minutes," +
            " overall_score = @overall_score," +
            " acceleration_score = @acceleration_score," +
            " braking_score = @braking_score," +
            " cornering_score = @cornering_score," +
            " speeding_score = @speeding_score," +
            " efficiency_score = @efficiency_score" +
            " WHERE safety_score_id = @safety_score_id";

        BindParameters(command, driverSafetyScore, true);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteByIdAsync(long safetyScoreId) {
        await using DbConnection connection = await dataSource.OpenConnectionAsync();
        await using DbCommand command = connection.CreateCommand();
        command.CommandText =
            "DELETE FROM driver_safety_scores" +
            " WHERE safety_score_id = @safety_score_id";

        StaticUtilities.AddParameter(command, "@safety_score_id", safetyScoreId, DbType.Int64);

        int rowsAffected = await command.ExecuteNonQueryAsync();
        return rowsAffected > 0;
    }

    private static void BindParameters(DbCommand command, DriverSafetyScore driverSafetyScore, bool includeId) {
        StaticUtilities.AddParameter(command, "@driver_id", driverSafetyScore.DriverId, DbType.Int64);
        StaticUtilities.AddParameter(command, "@evaluation_period_start", driverSafetyScore.EvaluationPeriodStart, DbType.Date);
        StaticUtilities.AddParameter(command, "@evaluation_period_end", driverSafetyScore.EvaluationPeriodEnd, DbType.Date);
        StaticUtilities.AddParameter(command, "@total_trips", driverSafetyScore.TotalTrips, DbType.Int32);
        StaticUtilities.AddParameter(command, "@total_distance_km", driverSafetyScore.TotalDistanceKm, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@total_duration_hours", driverSafetyScore.TotalDurationHours, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@harsh_acceleration_count", driverSafetyScore.HarshAccelerationCount, DbType.Int32);
        StaticUtilities.AddParameter(command, "@harsh_braking_count", driverSafetyScore.HarshBrakingCount, DbType.Int32);
        StaticUtilities.AddParameter(command, "@harsh_cornering_count", driverSafetyScore.HarshCorneringCount, DbType.Int32);
        StaticUtilities.AddParameter(command, "@speeding_count", driverSafetyScore.SpeedingCount, DbType.Int32);
        StaticUtilities.AddParameter(command, "@idling_minutes", driverSafetyScore.IdlingMinutes, DbType.Int32);
        StaticUtilities.AddParameter(command, "@overall_score", driverSafetyScore.OverallScore, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@acceleration_score", driverSafetyScore.AccelerationScore, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@braking_score", driverSafetyScore.BrakingScore, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@cornering_score", driverSafetyScore.CorneringScore, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@speeding_score", driverSafetyScore.SpeedingScore, DbType.Decimal);
        StaticUtilities.AddParameter(command, "@efficiency_score", driverSafetyScore.EfficiencyScore, DbType.Decimal);
        if (includeId) {
            StaticUtilities.AddParameter(command, "@safety_score_id", driverSafetyScore.SafetyScoreId, DbType.Int64);
        }
    }

    private static async Task<DriverSafetyScore> MapRowAsync(DbDataReader dataReader) {
        DriverSafetyScore driverSafetyScore = new(
            await dataReader.GetFieldValueAsync<long>(0),
            await dataReader.GetFieldValueAsync<long>(1),
            await dataReader.GetFieldValueAsync<DateOnly>(2),
            await dataReader.GetFieldValueAsync<DateOnly>(3),
            await dataReader.GetFieldValueAsync<int>(4),
            await dataReader.GetFieldValueAsync<decimal>(5),
            await dataReader.GetFieldValueAsync<decimal>(6),
            await dataReader.GetFieldValueAsync<int>(7),
            await dataReader.GetFieldValueAsync<int>(8),
            await dataReader.GetFieldValueAsync<int>(9),
            await dataReader.GetFieldValueAsync<int>(10),
            await dataReader.GetFieldValueAsync<int>(11),
            await dataReader.GetFieldValueAsync<decimal>(12),
            await dataReader.IsDBNullAsync(13) ? null : await dataReader.GetFieldValueAsync<decimal>(13),
            await dataReader.IsDBNullAsync(14) ? null : await dataReader.GetFieldValueAsync<decimal>(14),
            await dataReader.IsDBNullAsync(15) ? null : await dataReader.GetFieldValueAsync<decimal>(15),
            await dataReader.IsDBNullAsync(16) ? null : await dataReader.GetFieldValueAsync<decimal>(16),
            await dataReader.IsDBNullAsync(17) ? null : await dataReader.GetFieldValueAsync<decimal>(17),
            await dataReader.GetFieldValueAsync<DateTime>(18)
        );
        return driverSafetyScore;
    }
}
