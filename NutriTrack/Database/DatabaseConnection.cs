using System;
using Microsoft.Data.SqlClient;

namespace NutriTrack
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString =
            @"Server=marawan;
              Database=NutriTrackDB;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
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
