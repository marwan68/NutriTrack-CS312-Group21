using System;
using System.Collections.Generic;
using System.Linq;

namespace NutriTrack
{
    // In-memory cache for the currently logged-in user's SQL Server data.
    // SQL Server remains the permanent source of truth.
    internal static class TrackingData
    {
        internal static int CurrentUserID { get; set; }
        internal static string CurrentUserName { get; set; }
        internal static string CurrentUserEmail { get; set; }
        internal static DateTime? CurrentUserCreatedAt { get; set; }
        internal static int? CurrentUserAge { get; set; }
        internal static string CurrentUserGender { get; set; }
        internal static byte[] CurrentUserPhoto { get; set; }
        internal static string GoalType { get; set; } = "Lose Weight";

        internal record Meal(
            string Name,
            string Type,
            DateTime Date,
            decimal Calories,
            decimal Protein,
            decimal Carbs,
            decimal Fat,
            int MealID = 0,
            TimeSpan? Time = null,
            string Notes = null,
            byte[] Photo = null
        );

        internal static readonly List<Meal> Meals = new();
        internal static readonly SortedDictionary<DateTime, decimal> Weights = new();
        internal static readonly Dictionary<DateTime, int> WaterRecords = new();

        internal static int CalorieGoal = 2000;
        internal static decimal ProteinGoal = 120m;
        internal static decimal CarbsGoal = 250m;
        internal static decimal FatGoal = 70m;
        internal static int WaterGoalMl = 2500;
        internal static decimal WeightGoal = 65m;
        internal static decimal Height = 165m;

        internal static int WaterTodayMl =>
            WaterRecords.TryGetValue(DateTime.Today, out int ml) ? ml : 0;

        internal static int WaterPercent =>
            WaterGoalMl > 0
                ? (int)Math.Round(100m * WaterTodayMl / WaterGoalMl, MidpointRounding.AwayFromZero)
                : 0;

        // Kept for UI compatibility; permanent water saving is done by NutriTrackRepository.
        internal static void LogWater(int ml)
        {
            if (ml <= 0) throw new ArgumentOutOfRangeException(nameof(ml));
            WaterRecords[DateTime.Today] = checked(WaterTodayMl + ml);
        }

        internal static IEnumerable<Meal> Today =>
            Meals.Where(m => m.Date.Date == DateTime.Today);

        // Consecutive calendar days with at least one meal. Yesterday can keep a
        // streak alive until the user logs their first meal today.
        internal static int CurrentMealStreak
        {
            get
            {
                DateTime today = DateTime.Today;
                var dates = Meals.Select(m => m.Date.Date)
                    .Where(date => date <= today).ToHashSet();
                DateTime day = dates.Contains(today) ? today : today.AddDays(-1);
                int streak = 0;
                while (dates.Contains(day))
                {
                    streak++;
                    if (day == DateTime.MinValue.Date) break;
                    day = day.AddDays(-1);
                }
                return streak;
            }
        }

        internal static decimal Calories => Today.Sum(m => m.Calories);
        internal static decimal Protein => Today.Sum(m => m.Protein);
        internal static decimal Carbs => Today.Sum(m => m.Carbs);
        internal static decimal Fat => Today.Sum(m => m.Fat);

        internal static int MacroPercent(decimal grams, decimal goal) =>
            goal > 0
                ? (int)Math.Round(100m * grams / goal, MidpointRounding.AwayFromZero)
                : 0;

        internal static int MacroScale
        {
            get
            {
                int highest = Math.Max(
                    MacroPercent(Protein, ProteinGoal),
                    Math.Max(MacroPercent(Carbs, CarbsGoal), MacroPercent(Fat, FatGoal))
                );
                return Math.Max(100, (int)(Math.Ceiling(highest / 100m) * 100));
            }
        }

        internal static int Percent =>
            CalorieGoal > 0
                ? (int)Math.Round(100m * Calories / CalorieGoal, MidpointRounding.AwayFromZero)
                : 0;

        internal static string Remaining =>
            Calories <= CalorieGoal
                ? $"{CalorieGoal - Calories:N0} kcal remaining today"
                : $"{Calories - CalorieGoal:N0} kcal over goal";

        internal static decimal Start => Weights.Count > 0 ? Weights.First().Value : 0m;
        internal static decimal Current => Weights.Count > 0 ? Weights.Last().Value : 0m;
        internal static decimal Change => Weights.Count > 0 ? Current - Start : 0m;

        internal static KeyValuePair<DateTime, decimal>[] WeightPeriod(int days) =>
            Weights.Where(w => w.Key >= DateTime.Today.AddDays(1 - days) && w.Key <= DateTime.Today).ToArray();

        internal static void ClearSession()
        {
            CurrentUserID = 0;
            CurrentUserName = null;
            CurrentUserEmail = null;
            CurrentUserCreatedAt = null;
            CurrentUserAge = null;
            CurrentUserGender = null;
            CurrentUserPhoto = null;
            GoalType = "Lose Weight";
            Meals.Clear();
            Weights.Clear();
            WaterRecords.Clear();
            CalorieGoal = 2000;
            ProteinGoal = 120m;
            CarbsGoal = 250m;
            FatGoal = 70m;
            WaterGoalMl = 2500;
            WeightGoal = 65m;
            Height = 165m;
        }
    }
}
