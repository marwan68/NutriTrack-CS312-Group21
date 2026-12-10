using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace NutriTrack
{
    /// <summary>
    /// Central ADO.NET data-access layer for NutriTrack.
    /// Every user-owned query is scoped by the currently authenticated UserID.
    /// </summary>
    internal static class NutriTrackRepository
    {
        private static int RequireUserID()
        {
            if (TrackingData.CurrentUserID <= 0)
                throw new InvalidOperationException("No user is currently logged in. Please login again.");
            return TrackingData.CurrentUserID;
        }

        /// <summary>
        /// Authenticates an existing NutriTrack account by numeric UserID or registered email.
        /// The password is always verified; knowing an ID alone never grants access.
        /// </summary>
        internal static bool TryAuthenticate(string identifier, string password, out string message)
        {
            message = "User ID/email or password is incorrect.";

            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrEmpty(password))
            {
                message = "Enter your User ID or email and password.";
                return false;
            }

            InputValidation.Login(identifier, password);
            string trimmedIdentifier = identifier.Trim();
            bool isUserID = int.TryParse(trimmedIdentifier, out int parsedUserID) && parsedUserID > 0;

            const string selectByID = @"
                SELECT UserID, FullName, Email, PasswordHash
                FROM dbo.Users
                WHERE UserID = @UserID;";

            const string selectByEmail = @"
                SELECT UserID, FullName, Email, PasswordHash
                FROM dbo.Users
                WHERE Email = @Email;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(
                    isUserID ? selectByID : selectByEmail, connection))
                {
                    if (isUserID)
                        command.Parameters.Add("@UserID", SqlDbType.Int).Value = parsedUserID;
                    else
                        command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = trimmedIdentifier;

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return false;

                        string storedHash = reader.IsDBNull(3) ? null : reader.GetString(3);
                        if (!PasswordHashing.VerifyPassword(password, storedHash))
                            return false;

                        TrackingData.CurrentUserID = reader.GetInt32(0);
                        TrackingData.CurrentUserName = reader.IsDBNull(1)
                            ? "NutriTrack User"
                            : reader.GetString(1);
                        TrackingData.CurrentUserEmail = reader.IsDBNull(2)
                            ? null
                            : reader.GetString(2);
                    }
                }
            }

            message = "Login successful.";
            return true;
        }

        /// <summary>
        /// Demonstrates ExecuteScalar for meaningful single-value retrieval:
        /// COUNT, SUM, MAX and MIN for the signed-in user's saved meals.
        /// </summary>
        internal static (int Count, decimal TotalCalories, decimal MaximumCalories, decimal MinimumCalories)
            GetCurrentUserMealSummary()
        {
            int userID = RequireUserID();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                int count = Convert.ToInt32(ExecuteUserScalar(
                    connection,
                    "SELECT COUNT(*) FROM dbo.Meals WHERE UserID = @UserID;",
                    userID));

                decimal total = Convert.ToDecimal(ExecuteUserScalar(
                    connection,
                    "SELECT COALESCE(SUM(Calories), CONVERT(decimal(10,2), 0)) FROM dbo.Meals WHERE UserID = @UserID;",
                    userID));

                decimal maximum = Convert.ToDecimal(ExecuteUserScalar(
                    connection,
                    "SELECT COALESCE(MAX(Calories), CONVERT(decimal(10,2), 0)) FROM dbo.Meals WHERE UserID = @UserID;",
                    userID));

                decimal minimum = Convert.ToDecimal(ExecuteUserScalar(
                    connection,
                    "SELECT COALESCE(MIN(Calories), CONVERT(decimal(10,2), 0)) FROM dbo.Meals WHERE UserID = @UserID;",
                    userID));

                return (count, total, maximum, minimum);
            }
        }

        private static object ExecuteUserScalar(SqlConnection connection, string sql, int userID)
        {
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? 0 : value;
            }
        }

        private const string ReportSql = @"
                SET NOCOUNT ON;
                DECLARE @CalorieGoal INT = COALESCE(
                    (SELECT CalorieGoal FROM dbo.UserGoals WHERE UserID = @UserID), 2000);

                ;WITH Daily AS
                (
                    SELECT m.MealDate,
                           COUNT(*) AS MealCount,
                           SUM(m.Calories) AS TotalCalories,
                           SUM(m.ProteinG) AS TotalProteinG,
                           SUM(m.CarbsG) AS TotalCarbsG,
                           SUM(m.FatG) AS TotalFatG
                    FROM dbo.Meals AS m
                    WHERE m.UserID = @UserID
                      AND m.MealDate >= @FromDate
                      AND m.MealDate < @ToDateExclusive
                    GROUP BY m.MealDate
                )
                SELECT COALESCE(SUM(MealCount), 0) AS MealsLogged,
                       COALESCE(SUM(TotalCalories), 0) AS TotalCalories,
                       COALESCE(AVG(CAST(TotalCalories AS DECIMAL(18,2))), 0) AS AverageDailyCalories,
                       COALESCE(SUM(CASE WHEN TotalCalories <= @CalorieGoal THEN 1 ELSE 0 END), 0) AS GoalDays,
                       COUNT(*) AS LoggedDays,
                       @CalorieGoal AS CalorieGoal,
                       COALESCE(MAX(TotalCalories), 0) AS MaximumDailyCalories,
                       COALESCE(SUM(TotalProteinG), 0) AS TotalProteinG,
                       COALESCE(SUM(TotalCarbsG), 0) AS TotalCarbsG,
                       COALESCE(SUM(TotalFatG), 0) AS TotalFatG
                FROM Daily;

                SELECT m.MealDate, SUM(m.Calories) AS TotalCalories
                FROM dbo.Meals AS m
                WHERE m.UserID = @UserID
                  AND m.MealDate >= @FromDate
                  AND m.MealDate < @ToDateExclusive
                GROUP BY m.MealDate
                ORDER BY m.MealDate;

                SELECT mt.TypeName,
                       COUNT(*) AS MealCount,
                       COALESCE(SUM(m.Calories), 0) AS TotalCalories
                FROM dbo.Meals AS m
                INNER JOIN dbo.MealTypes AS mt ON mt.MealTypeID = m.MealTypeID
                WHERE m.UserID = @UserID
                  AND m.MealDate >= @FromDate
                  AND m.MealDate < @ToDateExclusive
                GROUP BY mt.TypeName
                ORDER BY COUNT(*) DESC, mt.TypeName;

                SELECT
                    (SELECT TOP (1) wr.WeightKg FROM dbo.WeightRecords AS wr
                     WHERE wr.UserID = @UserID AND wr.RecordDate >= @FromDate AND wr.RecordDate < @ToDateExclusive
                     ORDER BY wr.RecordDate ASC) AS StartWeight,
                    (SELECT TOP (1) wr.WeightKg FROM dbo.WeightRecords AS wr
                     WHERE wr.UserID = @UserID AND wr.RecordDate >= @FromDate AND wr.RecordDate < @ToDateExclusive
                     ORDER BY wr.RecordDate DESC) AS CurrentWeight,
                    (SELECT COUNT(*) FROM dbo.WeightRecords AS wr
                     WHERE wr.UserID = @UserID AND wr.RecordDate >= @FromDate AND wr.RecordDate < @ToDateExclusive) AS WeightEntries;

                SELECT COALESCE(SUM(CAST(w.AmountMl AS BIGINT)), 0) AS TotalWaterMl,
                       COUNT(*) AS WaterEntries,
                       COUNT(DISTINCT CAST(w.LoggedAt AS DATE)) AS WaterDays
                FROM dbo.WaterRecords AS w
                WHERE w.UserID = @UserID
                  AND w.LoggedAt >= @FromDate
                  AND w.LoggedAt < @ToDateExclusive;

                SELECT m.MealDate, m.MealTime, mt.TypeName, m.FoodName,
                       m.Calories, m.ProteinG, m.CarbsG, m.FatG
                FROM dbo.Meals AS m
                INNER JOIN dbo.MealTypes AS mt ON mt.MealTypeID = m.MealTypeID
                WHERE m.UserID = @UserID
                  AND m.MealDate >= @FromDate
                  AND m.MealDate < @ToDateExclusive
                ORDER BY m.MealDate, m.MealTime, m.MealID;

                SELECT RecordDate, WeightKg FROM dbo.WeightRecords
                WHERE UserID = @UserID AND RecordDate >= @FromDate AND RecordDate < @ToDateExclusive
                ORDER BY RecordDate;

                SELECT CAST(LoggedAt AS DATE) AS LogDate, SUM(CAST(AmountMl AS BIGINT)) AS TotalWaterMl,
                       COUNT(*) AS Entries
                FROM dbo.WaterRecords
                WHERE UserID = @UserID AND LoggedAt >= @FromDate AND LoggedAt < @ToDateExclusive
                GROUP BY CAST(LoggedAt AS DATE) ORDER BY LogDate;";


        /// <summary>
        /// Point 15: builds a report directly from the signed-in user's stored SQL Server data.
        /// The DataSet contains summary metrics, daily calorie totals, meal-type distribution,
        /// weight summary, water summary and detailed meal, weight and water records.
        /// </summary>
        internal static DataSet GetReportData(int days, DateTime? endDate = null)
        {
            if (days != 7 && days != 30 && days != 90)
                throw new ArgumentOutOfRangeException(nameof(days), "Report period must be 7, 30 or 90 days.");

            int userID = RequireUserID();
            DateTime reportEnd = (endDate ?? DateTime.Today).Date;
            DateTime fromDate = reportEnd.AddDays(1 - days);
            DateTime toDateExclusive = reportEnd.AddDays(1);

            const string sql = ReportSql;
            var dataSet = new DataSet("NutriTrackReport");
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                command.Parameters.Add("@FromDate", SqlDbType.Date).Value = fromDate.Date;
                command.Parameters.Add("@ToDateExclusive", SqlDbType.Date).Value = toDateExclusive.Date;

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.TableMappings.Add("Table", "Summary");
                    adapter.TableMappings.Add("Table1", "DailyCalories");
                    adapter.TableMappings.Add("Table2", "MealTypeDistribution");
                    adapter.TableMappings.Add("Table3", "WeightSummary");
                    adapter.TableMappings.Add("Table4", "WaterSummary");
                    adapter.TableMappings.Add("Table5", "MealDetails");
                    adapter.TableMappings.Add("Table6", "WeightDetails");
                    adapter.TableMappings.Add("Table7", "WaterDaily");
                    adapter.Fill(dataSet);
                }
            }

            return dataSet;
        }

        /// <summary>
        /// Reads the same eight report tables without blocking the Windows Forms thread.
        /// The caller captures userId before awaiting: this method never touches session caches.
        /// A serializable read transaction keeps totals and detail rows from changing between
        /// result sets. Cancellation aborts SQL I/O and disposing the transaction rolls it back.
        /// </summary>
        internal static async Task<DataSet> GetReportDataAsync(int userId, int days,
            DateTime endDate, CancellationToken cancellationToken,
            IProgress<ReportProgress> progress = null)
        {
            if (userId <= 0)
                throw new InvalidOperationException("Sign in before loading a nutrition report.");
            if (days != 7 && days != 30 && days != 90)
                throw new ArgumentOutOfRangeException(nameof(days), "Report period must be 7, 30 or 90 days.");

            string[] tableNames = { "Summary", "DailyCalories", "MealTypeDistribution", "WeightSummary",
                "WaterSummary", "MealDetails", "WeightDetails", "WaterDaily" };
            DateTime reportEnd = endDate.Date;
            var dataSet = new DataSet("NutriTrackReport");
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                progress?.Report(new ReportProgress(null, "Opening the report database..."));
                using SqlConnection connection = DatabaseConnection.GetConnection();
                await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
                using SqlTransaction transaction = (SqlTransaction)await connection
                    .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken).ConfigureAwait(false);
                using SqlCommand command = new SqlCommand(ReportSql, connection, transaction);
                command.CommandTimeout = 60;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                command.Parameters.Add("@FromDate", SqlDbType.Date).Value = reportEnd.AddDays(1 - days);
                command.Parameters.Add("@ToDateExclusive", SqlDbType.Date).Value = reportEnd.AddDays(1);

                progress?.Report(new ReportProgress(null, "Querying saved meals, weight and water records..."));
                using (SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false))
                {
                    for (int tableIndex = 0; tableIndex < tableNames.Length; tableIndex++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        var table = new DataTable(tableNames[tableIndex]);
                        for (int column = 0; column < reader.FieldCount; column++)
                            table.Columns.Add(reader.GetName(column), reader.GetFieldType(column));
                        dataSet.Tables.Add(table);
                        int rows = 0;
                        progress?.Report(new ReportProgress(null,
                            $"Loading {table.TableName} ({tableIndex + 1}/{tableNames.Length} tables)..."));
                        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                        {
                            cancellationToken.ThrowIfCancellationRequested();
                            var values = new object[reader.FieldCount];
                            reader.GetValues(values);
                            table.Rows.Add(values);
                            rows++;
                            if (rows % 250 == 0)
                                progress?.Report(new ReportProgress(null,
                                    $"Loading {table.TableName}: {rows:N0} rows read..."));
                        }
                        progress?.Report(new ReportProgress(null,
                            $"Loaded {tableIndex + 1}/{tableNames.Length} tables; {table.TableName}: {rows:N0} rows."));
                        if (tableIndex < tableNames.Length - 1 &&
                            !await reader.NextResultAsync(cancellationToken).ConfigureAwait(false))
                            throw new DataException("The report query returned an incomplete set of tables.");
                    }
                }
                cancellationToken.ThrowIfCancellationRequested();
                await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
                progress?.Report(new ReportProgress(100, "Saved report data loaded."));
                return dataSet;
            }
            catch
            {
                // Preserve cancellation/error information after releasing all partial rows.
                dataSet.Dispose();
                throw;
            }
        }

        internal static void LoadCurrentUserData()
        {
            int userID = RequireUserID();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                // User profile and goals
                const string profileQuery = @"
                    SELECT u.FullName, u.Email, u.Age, u.Gender, u.HeightCm, u.Photo,
                           g.CalorieGoal, g.ProteinGoalG, g.CarbsGoalG, g.FatGoalG,
                           g.WaterGoalMl, g.TargetWeightKg, g.GoalType, u.CreatedAt
                    FROM dbo.Users AS u
                    LEFT JOIN dbo.UserGoals AS g ON g.UserID = u.UserID
                    WHERE u.UserID = @UserID;";

                using (SqlCommand command = new SqlCommand(profileQuery, connection))
                {
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            throw new InvalidOperationException("The logged-in user could not be found in the database.");

                        TrackingData.CurrentUserName = reader.GetString(0);
                        TrackingData.CurrentUserEmail = reader.GetString(1);
                        TrackingData.CurrentUserAge = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2);
                        TrackingData.CurrentUserGender = reader.IsDBNull(3) ? null : reader.GetString(3);
                        TrackingData.Height = reader.IsDBNull(4) ? 165m : reader.GetDecimal(4);
                        TrackingData.CurrentUserPhoto = reader.IsDBNull(5) ? null : (byte[])reader[5];

                        if (reader.IsDBNull(6))
                            throw new InvalidOperationException("No UserGoals record exists for this account. Please create the user's goals first.");

                        TrackingData.CalorieGoal = reader.IsDBNull(6) ? 2000 : reader.GetInt32(6);
                        TrackingData.ProteinGoal = reader.IsDBNull(7) ? 120m : reader.GetDecimal(7);
                        TrackingData.CarbsGoal = reader.IsDBNull(8) ? 250m : reader.GetDecimal(8);
                        TrackingData.FatGoal = reader.IsDBNull(9) ? 70m : reader.GetDecimal(9);
                        TrackingData.WaterGoalMl = reader.IsDBNull(10) ? 2500 : reader.GetInt32(10);
                        TrackingData.WeightGoal = reader.IsDBNull(11) ? 65m : reader.GetDecimal(11);
                        TrackingData.GoalType = reader.IsDBNull(12) ? "Lose Weight" : reader.GetString(12);
                        TrackingData.CurrentUserCreatedAt = reader.IsDBNull(13) ? (DateTime?)null : reader.GetDateTime(13);
                    }
                }

                // Meals (including their database identity, notes and optional photo)
                TrackingData.Meals.Clear();
                const string mealsQuery = @"
                    SELECT m.MealID, m.FoodName, mt.TypeName, m.MealDate, m.MealTime,
                           m.Calories, m.ProteinG, m.CarbsG, m.FatG, m.Notes, m.Photo
                    FROM dbo.Meals AS m
                    INNER JOIN dbo.MealTypes AS mt ON mt.MealTypeID = m.MealTypeID
                    WHERE m.UserID = @UserID
                    ORDER BY m.MealDate DESC, m.MealTime DESC, m.MealID DESC;";

                using (SqlCommand command = new SqlCommand(mealsQuery, connection))
                {
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TrackingData.Meals.Add(ReadMeal(reader));
                        }
                    }
                }

                // Weight records
                TrackingData.Weights.Clear();
                const string weightQuery = @"
                    SELECT RecordDate, WeightKg
                    FROM dbo.WeightRecords
                    WHERE UserID = @UserID
                    ORDER BY RecordDate;";

                using (SqlCommand command = new SqlCommand(weightQuery, connection))
                {
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(0) && !reader.IsDBNull(1))
                                TrackingData.Weights[reader.GetDateTime(0).Date] = reader.GetDecimal(1);
                        }
                    }
                }

                // Water records grouped by calendar date
                TrackingData.WaterRecords.Clear();
                const string waterQuery = @"
                    SELECT CAST(LoggedAt AS date) AS RecordDate, SUM(AmountMl) AS TotalWaterMl
                    FROM dbo.WaterRecords
                    WHERE UserID = @UserID
                    GROUP BY CAST(LoggedAt AS date)
                    ORDER BY RecordDate;";

                using (SqlCommand command = new SqlCommand(waterQuery, connection))
                {
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(0) && !reader.IsDBNull(1))
                                TrackingData.WaterRecords[reader.GetDateTime(0).Date] = Convert.ToInt32(reader[1]);
                        }
                    }
                }
            }
        }

        // Point 7: disconnected retrieval of SQL-filtered meals and meal types.
        // CHARINDEX treats %, _, [, apostrophes and other user characters as literal text.
        internal static DataSet SearchMeals(string search, string mealType)
        {
            int userID = RequireUserID();
            search = (search ?? string.Empty).Trim();
            if (search.Length > 150)
                throw new ArgumentException("Search text must contain at most 150 characters.", nameof(search));
            if (mealType != null && mealType.Length > 30)
                throw new ArgumentException("Invalid meal type.", nameof(mealType));

            const string sql = @"
                SELECT m.MealID, m.FoodName, mt.TypeName, m.MealDate, m.MealTime,
                       m.Calories, m.ProteinG, m.CarbsG, m.FatG, m.Notes, m.Photo
                FROM dbo.Meals AS m
                INNER JOIN dbo.MealTypes AS mt ON mt.MealTypeID = m.MealTypeID
                WHERE m.UserID = @UserID
                  AND (@Search = N'' OR CHARINDEX(@Search, m.FoodName COLLATE Latin1_General_100_CI_AS) > 0)
                  AND (@MealType IS NULL OR mt.TypeName = @MealType)
                ORDER BY m.MealDate DESC, m.MealTime DESC, m.MealID DESC;

                SELECT MealTypeID, TypeName
                FROM dbo.MealTypes
                ORDER BY CASE TypeName
                    WHEN N'Breakfast' THEN 1
                    WHEN N'Lunch' THEN 2
                    WHEN N'Dinner' THEN 3
                    WHEN N'Snack' THEN 4
                    ELSE 5 END, TypeName;";

            var dataSet = new DataSet("NutriTrackMeals");
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 150).Value = search;
                command.Parameters.Add("@MealType", SqlDbType.NVarChar, 30).Value =
                    string.IsNullOrEmpty(mealType) ? (object)DBNull.Value : mealType;
                // Fill opens a closed connection and closes it again when finished.
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.TableMappings.Add("Table", "Meals");
                    adapter.TableMappings.Add("Table1", "MealTypes");
                    adapter.Fill(dataSet);
                    System.Diagnostics.Debug.Assert(connection.State == ConnectionState.Closed);
                }
            }
            return dataSet;
        }

        // Point 11: retrieve the selected record by primary key and owner before editing.
        internal static TrackingData.Meal GetMealByID(int mealID)
        {
            if (mealID <= 0) throw new ArgumentOutOfRangeException(nameof(mealID));
            int userID = RequireUserID();
            const string sql = @"
                SELECT m.MealID, m.FoodName, mt.TypeName, m.MealDate, m.MealTime,
                       m.Calories, m.ProteinG, m.CarbsG, m.FatG, m.Notes, m.Photo
                FROM dbo.Meals AS m
                INNER JOIN dbo.MealTypes AS mt ON mt.MealTypeID = m.MealTypeID
                WHERE m.MealID = @MealID AND m.UserID = @UserID;";
            using SqlConnection connection = DatabaseConnection.GetConnection();
            using SqlCommand command = new SqlCommand(sql, connection);
            command.Parameters.Add("@MealID", SqlDbType.Int).Value = mealID;
            command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
            connection.Open();
            using SqlDataReader reader = command.ExecuteReader();
            return reader.Read() ? ReadMeal(reader) : null;
        }

        // Connected retrieval remains in use for the full application cache.
        private static TrackingData.Meal ReadMeal(SqlDataReader reader)
        {
            return new TrackingData.Meal(
                reader.IsDBNull(1) ? "(Unnamed meal)" : reader.GetString(1),
                reader.IsDBNull(2) ? "Other" : reader.GetString(2),
                reader.IsDBNull(3) ? DateTime.Today : reader.GetDateTime(3).Date,
                reader.IsDBNull(5) ? 0m : reader.GetDecimal(5),
                reader.IsDBNull(6) ? 0m : reader.GetDecimal(6),
                reader.IsDBNull(7) ? 0m : reader.GetDecimal(7),
                reader.IsDBNull(8) ? 0m : reader.GetDecimal(8),
                reader.GetInt32(0),
                reader.IsDBNull(4) ? (TimeSpan?)null : reader.GetTimeSpan(4),
                reader.IsDBNull(9) ? null : reader.GetString(9),
                reader.IsDBNull(10) ? null : (byte[])reader[10]
            );
        }

        // Disconnected rows are mapped to the existing meal model for Edit/Delete.
        internal static TrackingData.Meal ReadMeal(DataRow row)
        {
            return new TrackingData.Meal(
                row.Field<string>("FoodName") ?? "(Unnamed meal)",
                row.Field<string>("TypeName") ?? "Other",
                (row.Field<DateTime?>("MealDate") ?? DateTime.Today).Date,
                row.Field<decimal?>("Calories") ?? 0m,
                row.Field<decimal?>("ProteinG") ?? 0m,
                row.Field<decimal?>("CarbsG") ?? 0m,
                row.Field<decimal?>("FatG") ?? 0m,
                row.Field<int>("MealID"),
                row.Field<TimeSpan?>("MealTime"),
                row.Field<string>("Notes"),
                row.Field<byte[]>("Photo")
            );
        }

        // CREATE: a new row; SQL Server generates the primary key.
        internal static int CreateMeal(string foodName, string mealType, DateTime mealDate,
            TimeSpan? mealTime, decimal calories, decimal protein, decimal carbs,
            decimal fat, string notes, byte[] photo) =>
            WriteMeal(0, foodName, mealType, mealDate, mealTime, calories, protein, carbs, fat, notes, photo);

        // UPDATE: the selected row, identified by its database primary key.
        internal static int UpdateMeal(int mealID, string foodName, string mealType, DateTime mealDate,
            TimeSpan? mealTime, decimal calories, decimal protein, decimal carbs,
            decimal fat, string notes, byte[] photo)
        {
            if (mealID <= 0) throw new ArgumentOutOfRangeException(nameof(mealID));
            return WriteMeal(mealID, foodName, mealType, mealDate, mealTime, calories, protein, carbs, fat, notes, photo);
        }

        private static int WriteMeal(
            int mealID, string foodName, string mealType, DateTime mealDate,
            TimeSpan? mealTime, decimal calories, decimal protein, decimal carbs,
            decimal fat, string notes, byte[] photo)
        {
            int userID = RequireUserID();
            InputValidation.Meal(foodName, mealType, mealDate, mealTime, calories, protein, carbs, fat, notes);

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                int mealTypeID;
                using (SqlCommand typeCommand = new SqlCommand(
                    "SELECT MealTypeID FROM dbo.MealTypes WHERE TypeName = @TypeName;", connection))
                {
                    typeCommand.Parameters.Add("@TypeName", SqlDbType.NVarChar, 30).Value = mealType;
                    object typeResult = typeCommand.ExecuteScalar();
                    if (typeResult == null || typeResult == DBNull.Value)
                        throw new InvalidOperationException("Meal type '" + mealType + "' was not found in dbo.MealTypes.");
                    mealTypeID = Convert.ToInt32(typeResult);
                }

                string sql = mealID <= 0
                    ? @"INSERT INTO dbo.Meals
                           (UserID, MealTypeID, FoodName, MealDate, MealTime, Calories, ProteinG, CarbsG, FatG, Notes, Photo)
                       VALUES
                           (@UserID, @MealTypeID, @FoodName, @MealDate, @MealTime, @Calories, @ProteinG, @CarbsG, @FatG, @Notes, @Photo);"
                    : @"UPDATE dbo.Meals
                       SET MealTypeID=@MealTypeID, FoodName=@FoodName, MealDate=@MealDate,
                           MealTime=@MealTime, Calories=@Calories, ProteinG=@ProteinG,
                           CarbsG=@CarbsG, FatG=@FatG, Notes=@Notes, Photo=@Photo
                       WHERE MealID=@MealID AND UserID=@UserID;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                    command.Parameters.Add("@MealTypeID", SqlDbType.Int).Value = mealTypeID;
                    command.Parameters.Add("@FoodName", SqlDbType.NVarChar, 150).Value = foodName.Trim();
                    command.Parameters.Add("@MealDate", SqlDbType.Date).Value = mealDate.Date;
                    command.Parameters.Add("@MealTime", SqlDbType.Time).Value = mealTime.HasValue ? (object)mealTime.Value : DBNull.Value;
                    AddDecimal(command, "@Calories", calories, 10, 2);
                    AddDecimal(command, "@ProteinG", protein, 8, 2);
                    AddDecimal(command, "@CarbsG", carbs, 8, 2);
                    AddDecimal(command, "@FatG", fat, 8, 2);
                    command.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value = string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes.Trim();
                    command.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = photo == null ? (object)DBNull.Value : photo;

                    if (mealID > 0)
                        command.Parameters.Add("@MealID", SqlDbType.Int).Value = mealID;

                    // INSERT and UPDATE both use ExecuteNonQuery as required in Point 4.
                    int affectedRows = command.ExecuteNonQuery();
                    if (affectedRows != 1)
                        throw new InvalidOperationException(affectedRows == 0
                            ? "No meal was saved. The selected meal may no longer exist."
                            : "Unexpected affected-row count: " + affectedRows);
                    return affectedRows;
                }
            }
        }

        internal static int DeleteMeal(int mealID)
        {
            if (mealID <= 0) throw new ArgumentOutOfRangeException(nameof(mealID));
            int userID = RequireUserID();
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "DELETE FROM dbo.Meals WHERE MealID=@MealID AND UserID=@UserID;", connection))
            {
                command.Parameters.Add("@MealID", SqlDbType.Int).Value = mealID;
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                connection.Open();
                int affectedRows = command.ExecuteNonQuery();
                if (affectedRows != 1)
                    throw new InvalidOperationException(affectedRows == 0
                        ? "The meal was not found for the current user."
                        : "Unexpected affected-row count: " + affectedRows);
                return affectedRows;
            }
        }

        internal static void SaveWeight(DateTime recordDate, decimal weightKg)
        {
            InputValidation.Weight(recordDate, weightKg);
            int userID = RequireUserID();

            // Point 14: the UPDATE/INSERT upsert is one atomic operation.
            // Both commands use the same connection and transaction. If the INSERT
            // fails (for example, a duplicate user/date race), the transaction rolls back.
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int updatedRows;
                        using (SqlCommand update = new SqlCommand(@"
                            UPDATE dbo.WeightRecords
                            SET WeightKg = @WeightKg
                            WHERE UserID = @UserID AND RecordDate = @RecordDate;",
                            connection, transaction))
                        {
                            update.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                            update.Parameters.Add("@RecordDate", SqlDbType.Date).Value = recordDate.Date;
                            AddDecimal(update, "@WeightKg", weightKg, 6, 2);
                            updatedRows = update.ExecuteNonQuery();
                        }

                        if (updatedRows == 0)
                        {
                            using (SqlCommand insert = new SqlCommand(@"
                                INSERT INTO dbo.WeightRecords(UserID, RecordDate, WeightKg)
                                VALUES(@UserID, @RecordDate, @WeightKg);",
                                connection, transaction))
                            {
                                insert.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                                insert.Parameters.Add("@RecordDate", SqlDbType.Date).Value = recordDate.Date;
                                AddDecimal(insert, "@WeightKg", weightKg, 6, 2);
                                if (insert.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("The weight record was not inserted.");
                            }
                        }
                        else if (updatedRows != 1)
                        {
                            throw new InvalidOperationException("Unexpected number of weight records updated: " + updatedRows);
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        DatabaseErrors.TryRollback(transaction);
                        throw;
                    }
                }
            }
        }

        internal static void AddWater(int amountMl)
        {
            int userID = RequireUserID();
            InputValidation.Water(amountMl);

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(
                "INSERT INTO dbo.WaterRecords(UserID, AmountMl, LoggedAt) VALUES(@UserID, @AmountMl, @LoggedAt);", connection))
            {
                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                command.Parameters.Add("@AmountMl", SqlDbType.Int).Value = amountMl;
                command.Parameters.Add("@LoggedAt", SqlDbType.DateTime2).Value = DateTime.Now;
                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        internal static void SaveProfile(
            string fullName, string email, int age, string gender, decimal heightCm,
            string goalType, decimal targetWeightKg, int calorieGoal, byte[] photo)
        {
            InputValidation.Profile(fullName, email, age, gender, heightCm, goalType, targetWeightKg, calorieGoal);
            int userID = RequireUserID();
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        const string userSql = @"
                            UPDATE dbo.Users
                            SET FullName=@FullName, Email=@Email, Age=@Age,
                                Gender=@Gender, HeightCm=@HeightCm, Photo=@Photo
                            WHERE UserID=@UserID;";
                        using (SqlCommand command = new SqlCommand(userSql, connection, transaction))
                        {
                            command.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName.Trim();
                            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = email.Trim();
                            command.Parameters.Add("@Age", SqlDbType.Int).Value = age;
                            command.Parameters.Add("@Gender", SqlDbType.NVarChar, 30).Value = string.IsNullOrWhiteSpace(gender) ? (object)DBNull.Value : gender;
                            AddDecimal(command, "@HeightCm", heightCm, 5, 2);
                            command.Parameters.Add("@Photo", SqlDbType.VarBinary, -1).Value = photo == null ? (object)DBNull.Value : photo;
                            command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                            int updatedUserRows = command.ExecuteNonQuery();
                            if (updatedUserRows != 1)
                                throw new InvalidOperationException("User profile was not found or the update affected an unexpected number of records.");
                        }

                        const string goalsSql = @"
                            UPDATE dbo.UserGoals
                            SET GoalType=@GoalType, TargetWeightKg=@TargetWeightKg,
                                CalorieGoal=@CalorieGoal
                            WHERE UserID=@UserID;";
                        using (SqlCommand command = new SqlCommand(goalsSql, connection, transaction))
                        {
                            command.Parameters.Add("@GoalType", SqlDbType.NVarChar, 50).Value = string.IsNullOrWhiteSpace(goalType) ? (object)DBNull.Value : goalType;
                            AddDecimal(command, "@TargetWeightKg", targetWeightKg, 6, 2);
                            command.Parameters.Add("@CalorieGoal", SqlDbType.Int).Value = calorieGoal;
                            command.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                            int updatedGoalRows = command.ExecuteNonQuery();
                            if (updatedGoalRows != 1)
                                throw new InvalidOperationException("User goals were not found or the update affected an unexpected number of records.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        DatabaseErrors.TryRollback(transaction);
                        throw;
                    }
                }
            }

            // The caller reloads separately after the transaction commits.
        }

        internal static byte[] ImageToBytes(Image image)
        {
            if (image == null) return null;
            using (MemoryStream stream = new MemoryStream())
            {
                image.Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
        }

        private static void AddDecimal(SqlCommand command, string name, decimal value, byte precision, byte scale)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
        }
    }
}
