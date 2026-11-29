using System.Text.RegularExpressions;
using Npgsql;

namespace Students.Api.Data;

public static partial class PostgresDatabaseInitializer
{
    public static void EnsureDatabaseExists(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            return;

        var builder = new NpgsqlConnectionStringBuilder(connectionString);
        var databaseName = builder.Database;
        if (string.IsNullOrWhiteSpace(databaseName))
            return;

        if (!SafeDbNameRegex().IsMatch(databaseName))
            throw new InvalidOperationException($"Nombre de base de datos no válido: '{databaseName}'.");

        builder.Database = "postgres";

        using var connection = new NpgsqlConnection(builder.ConnectionString);
        connection.Open();

        using var existsCmd = connection.CreateCommand();
        existsCmd.CommandText = "SELECT 1 FROM pg_database WHERE datname = @name;";
        existsCmd.Parameters.AddWithValue("name", databaseName);

        if (existsCmd.ExecuteScalar() is null)
        {
            using var createCmd = connection.CreateCommand();
            createCmd.CommandText = $"CREATE DATABASE \"{databaseName}\";";
            createCmd.ExecuteNonQuery();
        }
    }

    [GeneratedRegex("^[a-zA-Z0-9_]+$")]
    private static partial Regex SafeDbNameRegex();
}
