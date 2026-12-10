using System;
using Microsoft.Data.SqlClient;

namespace NutriTrack
{
    public static class DatabaseConnection
    {
        // Keep machine-specific settings outside source control. Visual Studio
        // installs LocalDB with the SQL Server Express LocalDB component.
        // Override this for an existing SQL Server / named instance / database.
        public const string ConnectionStringEnvironmentVariable = "NUTRITRACK_CONNECTION_STRING";
        private const string DefaultConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=NutriTrackDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;";

        public static SqlConnection GetConnection()
        {
            string configured = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable);
            return new SqlConnection(string.IsNullOrWhiteSpace(configured)
                ? DefaultConnectionString : configured);
        }

        // Used to verify ADO.NET connectivity without adding a test button to the UI.
        public static bool TestConnection(out string message)
        {
            try
            {
                using (SqlConnection connection = GetConnection())
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("SELECT 1;", connection))
                    {
                        command.ExecuteScalar();
                    }
                }

                message = "Database connected successfully.";
                return true;
            }
            catch (SqlException ex)
            {
                message = DatabaseErrors.Describe(ex);
                return false;
            }
            catch (Exception ex)
            {
                message = DatabaseErrors.DescribeUnexpected(ex);
                return false;
            }
        }
    }
}
