using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.IntegrationTests.Infrastructure;
using MySqlConnector;
using Xunit;

namespace MovieApi.IntegrationTests.Endpoints;

public class UserEndpointsTests : DatabaseTestBase
{
    [Fact]
    public async Task Register_ShouldStorePasswordHashAndReturnSafeResponse()
    {
        using var factory = new MovieApiFactory(Database);
        using var client = factory.CreateClient();
        const string password = "TestPassword123!";
        var data = new CreateUserDto("student1", password);

        using var response = await client.PostAsJsonAsync("/api/users", data);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("student1", body.GetProperty("username").GetString());
        Assert.False(body.TryGetProperty("password", out _));
        Assert.False(body.TryGetProperty("passwordHash", out _));
        Assert.Equal(2, body.EnumerateObject().Count());
        int id = body.GetProperty("id").GetInt32();

        await using var connection = new MySqlConnection(Database.ConnectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand(
            "SELECT password_hash FROM users WHERE id = @id;", connection);
        command.Parameters.AddWithValue("@id", id);

        object? stored = await command.ExecuteScalarAsync();
        string hash = Assert.IsType<string>(stored);
        Assert.NotEqual(password, hash);

        var hasher = new PasswordHasher<User>();
        var user = new User(id, "student1", hash);
        PasswordVerificationResult verification = hasher.VerifyHashedPassword(user, hash, password);
        Assert.NotEqual(PasswordVerificationResult.Failed, verification);
    }

    [Fact]
    public async Task Register_ShouldReturnConflict_WhenUsernameAlreadyExists()
    {
        using var factory = new MovieApiFactory(Database);
        using var client = factory.CreateClient();
        var data = new CreateUserDto("student1", "TestPassword123!");

        using var first = await client.PostAsJsonAsync("/api/users", data);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        using var second = await client.PostAsJsonAsync("/api/users", data);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    // ---------- Övning Del 4 ----------
    [Fact]
    public async Task Register_ShouldReturnBadRequest_WhenPasswordIsTooShort()
    {
        using var factory = new MovieApiFactory(Database);
        using var client = factory.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/users", new CreateUserDto("student1", "short"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        await using var connection = new MySqlConnection(Database.ConnectionString);
        await connection.OpenAsync();
        await using var command = new MySqlCommand("SELECT COUNT(*) FROM users;", connection);
        long count = Convert.ToInt64(await command.ExecuteScalarAsync());
        Assert.Equal(0L, count);
    }
}