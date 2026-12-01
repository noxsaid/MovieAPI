using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using MovieApi.DTOs;
using MovieApi.IntegrationTests.Infrastructure;
using Xunit;

namespace MovieApi.IntegrationTests.Endpoints;

public class AuthEndpointsTests : DatabaseTestBase
{
    [Fact]
    public async Task Auth_ShouldRegisterLoginKeepSessionAndLogout()
    {
        using var factory = new MovieApiFactory(Database);
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            HandleCookies = true,
            AllowAutoRedirect = false
        });

        var registration = new CreateUserDto("student1", "TestPassword123!");
        var login = new LoginDto("student1", "TestPassword123!");

        // 1. Registrera
        using var registerResponse = await client.PostAsJsonAsync("/api/users", registration);
        Assert.Equal(HttpStatusCode.Created, registerResponse.StatusCode);
        var user = await registerResponse.Content.ReadFromJsonAsync<UserResponseDto>();
        Assert.NotNull(user);
        Assert.Equal("student1", user.Username);

        // 2. Inte inloggad
        using var beforeLogin = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, beforeLogin.StatusCode);

        // 3. Logga in
        using var loginResponse = await client.PostAsJsonAsync("/api/auth/login", login);
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
        Assert.True(loginResponse.Headers.TryGetValues("Set-Cookie", out var cookies));
        Assert.Contains(cookies!, cookie => cookie.StartsWith("MovieApi.Session="));

        // 4. Sessionen finns kvar
        using var sessionResponse = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.OK, sessionResponse.StatusCode);
        var session = await sessionResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(session.GetProperty("authenticated").GetBoolean());
        Assert.Equal(user.Id, session.GetProperty("user").GetProperty("id").GetInt32());

        // 5. En annan klient delar inte sessionen
        using var otherClient = factory.CreateClient();
        using var otherSession = await otherClient.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, otherSession.StatusCode);

        // 6. Logga ut
        using var logoutResponse = await client.DeleteAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.NoContent, logoutResponse.StatusCode);

        // 7. Inte längre inloggad
        using var afterLogout = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    // ---------- Övning Del 4 ----------
    [Fact]
    public async Task Login_ShouldReturnUnauthorized_WhenPasswordIsWrong()
    {
        using var factory = new MovieApiFactory(Database);
        using var client = factory.CreateClient();

        using var register = await client.PostAsJsonAsync(
            "/api/users", new CreateUserDto("student1", "TestPassword123!"));
        Assert.Equal(HttpStatusCode.Created, register.StatusCode);

        using var login = await client.PostAsJsonAsync(
            "/api/auth/login", new LoginDto("student1", "WrongPassword123!"));
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);

        using var check = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, check.StatusCode);
    }
}