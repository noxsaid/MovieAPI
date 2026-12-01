using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace MovieApi.IntegrationTests.Infrastructure;

public class TestDatabase
{
    public string ConnectionString { get; }

    public TestDatabase()
    {
        ConnectionString = Environment.GetEnvironmentVariable(
            "MOVIE_API_TEST_CONNECTION_STRING")
            ?? throw new InvalidOperationException(
                "Missing test database connection string.");

        var settings = new MySqlConnectionStringBuilder(ConnectionString);

        if (settings.Database != "movie_api_test" ||
            settings.UserID != "movie_test_user")
        {
            throw new InvalidOperationException(
                "Integration tests must use movie_api_test and movie_test_user.");
        }
    }

    public IConfiguration CreateConfiguration()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:MovieDatabase"] = ConnectionString
            })
            .Build();
    }

    public async Task ResetAsync()
    {
        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();

        await using var moviesCommand = new MySqlCommand("DELETE FROM movies;", connection);
        await moviesCommand.ExecuteNonQueryAsync();

        await using var usersCommand = new MySqlCommand("DELETE FROM users;", connection);
        await usersCommand.ExecuteNonQueryAsync();
    }

    public async Task SeedMoviesAsync()
    {
        await using var connection = new MySqlConnection(ConnectionString);
        await connection.OpenAsync();

        await using var command = new MySqlCommand(
            """
            INSERT INTO movies (id, title, director, release_year)
            VALUES
                (1, 'Interstellar', 'Christopher Nolan', 2014),
                (2, 'The Matrix', 'The Wachowskis', 1999);
            """, connection);

        await command.ExecuteNonQueryAsync();
    }
}