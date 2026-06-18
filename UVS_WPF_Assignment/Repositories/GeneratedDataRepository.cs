using Microsoft.Data.Sqlite;

namespace UVS_WPF_Assignment.Repositories;

public sealed class GeneratedDataRepository : IGeneratedDataRepository
{
    private readonly string _connectionString;
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    public GeneratedDataRepository(string databasePath)
    {
        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        };

        _connectionString = builder.ToString();
    }

    public async Task InitializeAsync()
    {
        await using var connection = new SqliteConnection(_connectionString);
        await connection.OpenAsync();

        var command = connection.CreateCommand();
        command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS GeneratedData (
                ID INTEGER PRIMARY KEY AUTOINCREMENT,
                ThreadID INTEGER NOT NULL,
                Time TEXT NOT NULL,
                Data TEXT NOT NULL
            );
            """;

        await command.ExecuteNonQueryAsync();
    }

    public async Task SaveAsync(int threadId, DateTime timestamp, string data, CancellationToken cancellationToken)
    {
        await _writeLock.WaitAsync(cancellationToken);

        try
        {
            await using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            var command = connection.CreateCommand();
            command.CommandText =
                """
                INSERT INTO GeneratedData (ThreadID, Time, Data)
                VALUES ($threadId, $time, $data);
                """;
            command.Parameters.AddWithValue("$threadId", threadId);
            command.Parameters.AddWithValue("$time", timestamp.ToString("O"));
            command.Parameters.AddWithValue("$data", data);

            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        finally
        {
            _writeLock.Release();
        }
    }
}
