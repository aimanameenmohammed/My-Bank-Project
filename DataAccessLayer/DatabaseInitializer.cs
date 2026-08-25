using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace DataAccessLayer
{
    public static class DatabaseInitializer
    {
        public static void InitializeDatabase()
        {
            string connectionString =
                "Server=.;Database=master;User Id=sa;Password=123456;";

            string databaseName = "BankProject";

            using (SqlConnection connection =
                   new SqlConnection(connectionString))
            {
                connection.Open();

                string checkDatabaseQuery =
                    "SELECT COUNT(*) FROM sys.databases WHERE name = @DatabaseName";

                using (SqlCommand command =
                       new SqlCommand(checkDatabaseQuery, connection))
                {
                    command.Parameters.AddWithValue(
                        "@DatabaseName",
                        databaseName);

                    int databaseExists =
                        Convert.ToInt32(command.ExecuteScalar());

                    if (databaseExists == 0)
                    {
                        CreateDatabase(connection);
                    }
                }
            }
        }

        private static void CreateDatabase(SqlConnection connection)
        {
            string databaseScriptPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                @"..\..\..\Database\BankDatabase.sql"
            );

            databaseScriptPath =
                Path.GetFullPath(databaseScriptPath);

            if (!File.Exists(databaseScriptPath))
            {
                throw new FileNotFoundException(
                    "BankDatabase.sql was not found.",
                    databaseScriptPath
                );
            }

            string script =
                File.ReadAllText(databaseScriptPath);

            string[] batches =
                Regex.Split(
                    script,
                    @"^\s*GO\s*(?:--.*)?$",
                    RegexOptions.Multiline |
                    RegexOptions.IgnoreCase);

            foreach (string batch in batches)
            {
                string sql = batch.Trim();

                if (string.IsNullOrWhiteSpace(sql))
                    continue;

                using (SqlCommand command =
                       new SqlCommand(sql, connection))
                {
                    command.CommandTimeout = 120;
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}