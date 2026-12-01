using System.Net;
using System.Net.Http.Json;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.IntegrationTests.Infrastructure;
using Xunit;

namespace MovieApi.IntegrationTests.Endpoints;

public class MovieEndpointsTests : DatabaseTestBase
{
    [Fact]
    public async Task GetMovies_ShouldReturnSeededMovies()
    {
        await Database.SeedMoviesAsync();
        using var factory = new MovieApiFactory(Database);
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/api/movies");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        List<Movie>? movies = await response.Content.ReadFromJsonAsync<List<Movie>>();
        Assert.NotNull(movies);
        Assert.Equal(2, movies.Count);
        Assert.Contains(new Movie(1, "Interstellar", "Christopher Nolan", 2014), movies);
        Assert.Contains(new Movie(2, "The Matrix", "The Wachowskis", 1999), movies);
    }

    [Fact]
    public async Task MovieCrud_ShouldCreateReadUpdateAndDeleteMovie()
    {
        using var factory = new MovieApiFactory(Database);
        using var client = factory.CreateClient();
        var data = new CreateMovieDto("Gladiator", "Ridley Scott", 2000);

        // Create
        using var createResponse = await client.PostAsJsonAsync("/api/movies", data);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        Movie? created = await createResponse.Content.ReadFromJsonAsync<Movie>();
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal(data.Title, created.Title);

        string path = $"/api/movies/{created.Id}";
        Assert.Equal(path, createResponse.Headers.Location?.OriginalString);

        // Read
        using var readResponse = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, readResponse.StatusCode);
        Assert.Equal(created, await readResponse.Content.ReadFromJsonAsync<Movie>());

        // Update
        var update = new UpdateMovieDto("Gladiator Extended", "Ridley Scott", 2000);
        using var updateResponse = await client.PutAsJsonAsync(path, update);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        // Patch
        var patch = new PatchMovieDto(null, null, 2001);
        using var patchResponse = await client.PatchAsJsonAsync(path, patch);
        Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);

        using var updatedResponse = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, updatedResponse.StatusCode);
        var expected = new Movie(created.Id, "Gladiator Extended", "Ridley Scott", 2001);
        Assert.Equal(expected, await updatedResponse.Content.ReadFromJsonAsync<Movie>());

        // Delete
        using var deleteResponse = await client.DeleteAsync(path);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        using var missingResponse = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("abc")]
    public async Task GetMovie_ShouldReturnBadRequest_WhenIdIsInvalid(string id)
    {
        using var factory = new MovieApiFactory(Database);
        using var client = factory.CreateClient();

        using var response = await client.GetAsync($"/api/movies/{id}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}