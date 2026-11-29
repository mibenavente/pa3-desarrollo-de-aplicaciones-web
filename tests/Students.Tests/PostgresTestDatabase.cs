using Microsoft.Extensions.Configuration;
using Npgsql;
using Testcontainers.PostgreSql;

namespace Students.Tests.Integration;

public sealed class PostgresTestDatabase(string serviceFolderName, string dbPrefix) : IAsyncDisposable
{
    private PostgreSqlContainer? _container;
    private string? _adminConnectionString;
    private string? _tempDatabaseName;

    public string ConnectionString { get; private set; } = string.Empty;

    public async Task StartAsync()
    {
        var explicitConn = Environment.GetEnvironmentVariable("TEST_POSTGRES_CONNECTION");
        if (!string.IsNullOrWhiteSpace(explicitConn))
        {
            await CreateTemporaryDatabaseAsync(explicitConn);
            return;
        }

        try
        {
            _container = new PostgreSqlBuilder()
                .WithImage("postgres:16")
                .Build();
            await _container.StartAsync();
            ConnectionString = _container.GetConnectionString();
            return;
        }
        catch (Exception) when (_container is null || true)
        {
            if (_container is not null)
            {
                await _container.DisposeAsync();
                _container = null;
            }
        }

        var localConn = ResolveLocalConnectionString(serviceFolderName);
        await CreateTemporaryDatabaseAsync(localConn);
    }

    private async Task CreateTemporaryDatabaseAsync(string baseConnectionString)
    {
        var builder = new NpgsqlConnectionStringBuilder(baseConnectionString);
        _tempDatabaseName = $"{dbPrefix}_{Guid.NewGuid():N}"[..32];

        var adminBuilder = new NpgsqlConnectionStringBuilder(baseConnectionString)
        {
            Database = "postgres"
        };
        _adminConnectionString = adminBuilder.ConnectionString;

        try
        {
            await using var conn = new NpgsqlConnection(_adminConnectionString);
            await conn.OpenAsync();

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = $"CREATE DATABASE \"{_tempDatabaseName}\";";
            await cmd.ExecuteNonQueryAsync();
        }
        catch (PostgresException ex) when (ex.SqlState == "28P01")
        {
            throw new InvalidOperationException(
                $"Docker no está disponible y la conexión a PostgreSQL local falló por contraseña incorrecta (28P01). " +
                $"Configura tu contraseña real en 'src/{serviceFolderName}/appsettings.Development.json' " +
                $"o define la variable de entorno 'TEST_POSTGRES_CONNECTION'.",
                ex);
        }

        builder.Database = _tempDatabaseName;
        ConnectionString = builder.ConnectionString;
    }

    private static string ResolveLocalConnectionString(string serviceFolderName)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        string? serviceDir = null;

        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "src", serviceFolderName);
            if (Directory.Exists(candidate))
            {
                serviceDir = candidate;
                break;
            }
            dir = dir.Parent;
        }

        var configBuilder = new ConfigurationBuilder();
        if (serviceDir is not null)
        {
            configBuilder
                .SetBasePath(serviceDir)
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile("appsettings.Development.json", optional: true);
        }

        configBuilder.AddEnvironmentVariables();
        var config = configBuilder.Build();

        return config.GetConnectionString("Default")
               ?? "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=postgres";
    }

    public async ValueTask DisposeAsync()
    {
        if (_container is not null)
        {
            await _container.DisposeAsync();
            return;
        }

        if (!string.IsNullOrEmpty(_tempDatabaseName) && !string.IsNullOrEmpty(_adminConnectionString))
        {
            NpgsqlConnection.ClearAllPools();

            try
            {
                await using var conn = new NpgsqlConnection(_adminConnectionString);
                await conn.OpenAsync();

                await using (var terminateCmd = conn.CreateCommand())
                {
                    terminateCmd.CommandText =
                        "SELECT pg_terminate_backend(pid) FROM pg_stat_activity WHERE datname = @name AND pid <> pg_backend_pid();";
                    terminateCmd.Parameters.AddWithValue("name", _tempDatabaseName);
                    await terminateCmd.ExecuteNonQueryAsync();
                }

                await using (var dropCmd = conn.CreateCommand())
                {
                    dropCmd.CommandText = $"DROP DATABASE IF EXISTS \"{_tempDatabaseName}\";";
                    await dropCmd.ExecuteNonQueryAsync();
                }
            }
            catch
            {
                // Best-effort cleanup of ephemeral test database
            }
        }
    }
}
