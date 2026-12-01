using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.Repositories;
using MovieApi.IntegrationTests.Infrastructure;
using Xunit;

namespace MovieApi.IntegrationTests.Repositories;

public class MovieRepositoryTests : DatabaseTestBase
{
    [Fact]
    public async Task CreateMovie_ShouldSaveMovieInDatabase()
    {
        var repository = new MovieRepository(Database.CreateConfiguration());
        var data = new CreateMovieDto("Interstellar", "Christopher Nolan", 2014);

        Movie movie = await repository.CreateMovieAsync(data);

        Assert.True(movie.Id > 0);
        Movie? savedMovie = await repository.GetMovieAsync(movie.Id);
        Assert.NotNull(savedMovie);
        Assert.Equal(movie.Id, savedMovie.Id);
        Assert.Equal(data.Title, savedMovie.Title);
        Assert.Equal(data.Director, savedMovie.Director);
        Assert.Equal(data.ReleaseYear, savedMovie.ReleaseYear);
    }

    [Fact]
    public async Task GetMovies_ShouldReturnEmptyList_WhenDatabaseIsEmpty()
    {
        var repository = new MovieRepository(Database.CreateConfiguration());

        List<Movie> movies = await repository.GetMoviesAsync();

        Assert.Empty(movies);
    }

    [Fact]
    public async Task GetMovies_ShouldReturnSeededMovies()
    {
        await Database.SeedMoviesAsync();
        var repository = new MovieRepository(Database.CreateConfiguration());

        List<Movie> movies = await repository.GetMoviesAsync();

        Assert.Equal(2, movies.Count);
        Assert.Contains(new Movie(1, "Interstellar", "Christopher Nolan", 2014), movies);
        Assert.Contains(new Movie(2, "The Matrix", "The Wachowskis", 1999), movies);
    }

    [Fact]
    public async Task PatchMovie_ShouldOnlyChangeProvidedFields()
    {
        await Database.SeedMoviesAsync();
        var repository = new MovieRepository(Database.CreateConfiguration());
        var data = new PatchMovieDto("New title", null, null);

        Movie? result = await repository.PatchMovieAsync(1, data);

        Assert.NotNull(result);
        Movie? saved = await repository.GetMovieAsync(1);
        Assert.Equal(new Movie(1, "New title", "Christopher Nolan", 2014), saved);
    }

    [Fact]
    public async Task DeleteMovie_ShouldRemoveMovieFromDatabase()
    {
        await Database.SeedMoviesAsync();
        var repository = new MovieRepository(Database.CreateConfiguration());

        bool deleted = await repository.DeleteMovieAsync(1);

        Assert.True(deleted);
        Assert.Null(await repository.GetMovieAsync(1));
        Assert.NotNull(await repository.GetMovieAsync(2));
    }

    // ---------- Övning Del 4 ----------

    [Fact]
    public async Task GetMovie_ShouldReturnSeededMovie()
    {
        await Database.SeedMoviesAsync();
        var repository = new MovieRepository(Database.CreateConfiguration());

        Movie? movie = await repository.GetMovieAsync(2);

        Assert.Equal(new Movie(2, "The Matrix", "The Wachowskis", 1999), movie);
    }

    [Fact]
    public async Task UpdateMovie_ShouldReplaceAllFields()
    {
        await Database.SeedMoviesAsync();
        var repository = new MovieRepository(Database.CreateConfiguration());
        var data = new UpdateMovieDto("Interstellar IMAX", "C. Nolan", 2015);

        Movie? result = await repository.UpdateMovieAsync(1, data);

        var expected = new Movie(1, "Interstellar IMAX", "C. Nolan", 2015);
        Assert.Equal(expected, result);
        Assert.Equal(expected, await repository.GetMovieAsync(1));
    }

    [Fact]
    public async Task DeleteMovie_ShouldReturnFalse_WhenMovieDoesNotExist()
    {
        await Database.SeedMoviesAsync();
        var repository = new MovieRepository(Database.CreateConfiguration());

        bool deleted = await repository.DeleteMovieAsync(999);

        Assert.False(deleted);
        Assert.Equal(2, (await repository.GetMoviesAsync()).Count);
    }
}