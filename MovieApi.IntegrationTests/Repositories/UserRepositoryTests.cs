using Microsoft.AspNetCore.Identity;
using MovieApi.Models;
using MovieApi.Repositories;
using MovieApi.IntegrationTests.Infrastructure;
using MySqlConnector;
using Xunit;

namespace MovieApi.IntegrationTests.Repositories;

public class UserRepositoryTests : DatabaseTestBase
{
    [Fact]
    public async Task CreateUser_ShouldRejectDuplicateUsername()
    {
        var repository = new UserRepository(Database.CreateConfiguration());
        var hasher = new PasswordHasher<User>();
        var user = new User(0, "student1", "");
        string hash = hasher.HashPassword(user, "TestPassword123!");

        await repository.CreateUserAsync(user.Username, hash);

        MySqlException exception = await Assert.ThrowsAsync<MySqlException>(
            () => repository.CreateUserAsync(user.Username, hash));

        Assert.Equal(1062, exception.Number);
    }
}