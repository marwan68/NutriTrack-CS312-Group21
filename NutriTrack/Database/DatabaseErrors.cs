using System;
using System.Diagnostics;
using Microsoft.Data.SqlClient;

namespace NutriTrack
{
    // Point 13: consistent messages without exposing raw SQL or connection details.
    internal static class DatabaseErrors
    {
        internal static string Describe(SqlException ex)
        {
            Trace.TraceError("NutriTrack SQL error {0}, state {1}, class {2}.", ex.Number, ex.State, ex.Class);
            string message = ex.Number switch
            {
                -2 => "The database operation timed out. Check the connection and verify whether the change was saved before retrying.",
                -1 or 2 or 20 or 26 or 40 or 53 or 64 or 121 or 233 or 258 or 10053 or 10054 or 10060 or 11001 => "Cannot reach SQL Server. Check the server name, service and network connection.",
                18456 or 18452 or 4060 or 916 or 229 => "Database access failed. Check the SQL Server account, database name and permissions.",
                2601 or 2627 => "A record with this unique value already exists. Check the email or other unique field.",
                547 => "The value conflicts with a database relationship or constraint. Check your selection and entered values.",
                515 => "A required database value is missing.",
                245 or 248 or 257 or 8114 or 8115 or 8152 or 2628 or 241 or 242 => "A value has an invalid format, length or numeric range for the database.",
                207 or 208 or 2812 or 201 => "A required database object or column is missing or incompatible. Check the database setup scripts.",
                1205 or 1222 => "The database is busy. Reload the records and try again.",
                _ => "SQL Server could not complete the operation. Check the database setup or contact your project team."
            };
            return message + "\nSQL error number: " + ex.Number;
        }

        // Preserve the original exception if the connection is lost during rollback.
        internal static void TryRollback(SqlTransaction transaction)
        {
            try { transaction.Rollback(); }
            catch (SqlException rollbackError)
            {
                Trace.TraceError("Transaction rollback failed: SQL error {0}.", rollbackError.Number);
            }
            catch (InvalidOperationException rollbackError)
            {
                Trace.TraceError("Transaction rollback unavailable: {0}.", rollbackError.GetType().Name);
            }
        }

        internal static string DescribeUnexpected(Exception ex)
        {
            Trace.TraceError("NutriTrack operation failed: {0}.", ex.GetType().FullName);
            if (ex is ArgumentException || ex is InvalidOperationException)
                return ex.Message;
            return "An unexpected error occurred (" + ex.GetType().Name + "). Check the application configuration and try again.";
        }
    }
}
