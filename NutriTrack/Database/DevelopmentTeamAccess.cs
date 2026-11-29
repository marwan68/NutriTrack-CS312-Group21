#if DEBUG
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Microsoft.Data.SqlClient;

namespace NutriTrack
{
    // Local development convenience only; never authenticates ordinary accounts.
    internal static class DevelopmentTeamAccess
    {
        private const string RosterFile = "TeamMembers.local.tsv";
        private sealed record Member(string Slot, string UniversityID, string Name);

        private static Member[] ReadRoster()
        {
            string path = Path.Combine(AppContext.BaseDirectory, RosterFile);
            if (!File.Exists(path))
                throw new InvalidOperationException("Local team roster is missing. Restore TeamMembers.local.tsv and rebuild in Debug mode.");

            var members = new List<Member>();
            foreach (string line in File.ReadAllLines(path))
            {
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                    continue;
                string[] fields = line.Split('\t');
                if (fields.Length != 3)
                    throw new InvalidOperationException("Invalid local team roster format.");
                string slot = fields[0].Trim();
                string id = fields[1].Trim();
                string name = fields[2].Trim();
                if (!int.TryParse(slot, out int slotNumber) || slotNumber < 1 || slotNumber > 6 ||
                    slot != slotNumber.ToString("00") || id.Length != 9 ||
                    id.Any(c => c < '0' || c > '9') || name.Length == 0 || name.Length > 100)
                    throw new InvalidOperationException("Invalid entry in local team roster.");
                members.Add(new Member(slot, id, name));
            }
            if (members.Count != 6 || members.Select(m => m.Slot).Distinct().Count() != 6 ||
                members.Select(m => m.UniversityID).Distinct().Count() != 6)
                throw new InvalidOperationException("The local team roster must contain six unique members.");
            return members.ToArray();
        }

        internal static bool TryLogin(string universityID, out string memberName, out string message)
        {
            InputValidation.UniversityID(universityID);
            memberName = null;
            message = "University ID is not authorized for team development access.";
            Member member = ReadRoster().FirstOrDefault(m =>
                string.Equals(m.UniversityID, universityID?.Trim(), StringComparison.Ordinal));
            if (member == null)
                return false;

            // Stable development-only identity, unrelated to the normal UserID or email.
            // The marker cannot pass the regular PBKDF2 password verifier.
            string marker = "NUTRITRACK_DEV_TEAM_V1:" + member.Slot;
            string defaultEmail = $"nutritrack-dev-team-{member.Slot}@example.invalid";
            int userID;
            string fullName;
            string email;

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    // Find only the dedicated development account. Never attach to a real account.
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT UserID, FullName, Email FROM dbo.Users WITH (UPDLOCK, HOLDLOCK)
                        WHERE PasswordHash = @Marker;", connection, transaction))
                    {
                        cmd.Parameters.Add("@Marker", SqlDbType.NVarChar, 512).Value = marker;
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userID = reader.GetInt32(0);
                                fullName = reader.GetString(1);
                                email = reader.GetString(2);
                                if (reader.Read())
                                    throw new InvalidOperationException("Duplicate development accounts found; contact your project team.");
                            }
                            else
                            {
                                userID = 0;
                                fullName = member.Name;
                                email = defaultEmail;
                            }
                        }
                    }

                    if (userID == 0)
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
                            INSERT INTO dbo.Users (FullName, Email, PasswordHash)
                            VALUES (@Name, @Email, @Marker);
                            SELECT CAST(SCOPE_IDENTITY() AS int);", connection, transaction))
                        {
                            cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = fullName;
                            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = email;
                            cmd.Parameters.Add("@Marker", SqlDbType.NVarChar, 512).Value = marker;
                            userID = Convert.ToInt32(cmd.ExecuteScalar());
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
                        IF NOT EXISTS (SELECT 1 FROM dbo.UserGoals WHERE UserID = @UserID)
                            INSERT INTO dbo.UserGoals (UserID) VALUES (@UserID);", connection, transaction))
                    {
                        cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userID;
                        cmd.ExecuteNonQuery();
                    }
                    transaction.Commit();
                } // An uncommitted transaction is rolled back on disposal.
            }

            TrackingData.ClearSession();
            TrackingData.CurrentUserID = userID;
            TrackingData.CurrentUserName = fullName;
            TrackingData.CurrentUserEmail = email;
            memberName = member.Name;
            message = "Development login successful.";
            return true;
        }
    }
}
#endif
