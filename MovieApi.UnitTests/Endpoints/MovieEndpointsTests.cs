using Microsoft.AspNetCore.Http;
using MovieApi.DTOs;
using MovieApi.Endpoints;
using MovieApi.Models;
using MovieApi.Repositories;
using NSubstitute;
using Xunit;

namespace MovieApi.UnitTests.Endpoints;

public class MovieEndpointsTests
{
    [Fact]
    public async Task GetMovieById_ReturnsOk_WhenMovieExists()
    {
        // Arrange
        var repository = Substitute.For<IMovieRepository>();
        var movie = new Movie(1, "Interstellar", "Christopher Nolan", 2014);
        repository.GetMovieAsync(1).Returns(Task.FromResult<Movie?>(movie));

        // Act
        IResult result = await MovieEndpoints.GetMovieByIdAsync(1, repository);

        // Assert
        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status200OK, status.StatusCode);

        var body = Assert.IsAssignableFrom<IValueHttpResult>(result);
        Assert.Equal(movie, Assert.IsType<Movie>(body.Value));
    }

    [Fact]
    public async Task GetMovieById_ReturnsNotFound_WhenMovieDoesNotExist()
    {
        var repository = Substitute.For<IMovieRepository>();
        repository.GetMovieAsync(99).Returns(Task.FromResult<Movie?>(null));

        IResult result = await MovieEndpoints.GetMovieByIdAsync(99, repository);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, status.StatusCode);

        await repository.Received(1).GetMovieAsync(99);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public async Task GetMovieById_ReturnsBadRequest_WhenIdIsInvalid(int id)
    {
        var repository = Substitute.For<IMovieRepository>();

        IResult result = await MovieEndpoints.GetMovieByIdAsync(id, repository);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, status.StatusCode);

        await repository.DidNotReceive().GetMovieAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task CreateMovie_ReturnsCreated_WhenDataIsValid()
    {
        var repository = Substitute.For<IMovieRepository>();
        var data = new CreateMovieDto("Inception", "Christopher Nolan", 2010);
        var movie = new Movie(10, "Inception", "Christopher Nolan", 2010);
        repository.CreateMovieAsync(data).Returns(Task.FromResult(movie));

        IResult result = await MovieEndpoints.CreateMovieAsync(data, repository);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status201Created, status.StatusCode);

        var body = Assert.IsAssignableFrom<IValueHttpResult>(result);
        Assert.Equal(movie, Assert.IsType<Movie>(body.Value));

        await repository.Received(1).CreateMovieAsync(data);
    }

    [Theory]
    [InlineData("", "Christopher Nolan", 2010)]
    [InlineData("Inception", " ", 2010)]
    [InlineData("Inception", "Christopher Nolan", 1887)]
    public async Task CreateMovie_ReturnsBadRequest_WhenDataIsInvalid(
        string title, string director, int releaseYear)
    {
        var repository = Substitute.For<IMovieRepository>();
        var data = new CreateMovieDto(title, director, releaseYear);

        IResult result = await MovieEndpoints.CreateMovieAsync(data, repository);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, status.StatusCode);

        await repository.DidNotReceive().CreateMovieAsync(Arg.Any<CreateMovieDto>());
    }

    // ---------- Övning Del 3: DELETE ----------

    [Fact]
    public async Task DeleteMovie_ReturnsNoContent_WhenMovieExists()
    {
        var repository = Substitute.For<IMovieRepository>();
        repository.DeleteMovieAsync(5).Returns(Task.FromResult(true));

        IResult result = await MovieEndpoints.DeleteMovieByIdAsync("5", repository);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status204NoContent, status.StatusCode);
        await repository.Received(1).DeleteMovieAsync(5);
    }

    [Fact]
    public async Task DeleteMovie_ReturnsNotFound_WhenMovieDoesNotExist()
    {
        var repository = Substitute.For<IMovieRepository>();
        repository.DeleteMovieAsync(99).Returns(Task.FromResult(false));

        IResult result = await MovieEndpoints.DeleteMovieByIdAsync("99", repository);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, status.StatusCode);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("abc")]
    public async Task DeleteMovie_ReturnsBadRequest_WhenIdIsInvalid(string id)
    {
        var repository = Substitute.For<IMovieRepository>();

        IResult result = await MovieEndpoints.DeleteMovieByIdAsync(id, repository);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, status.StatusCode);
        await repository.DidNotReceive().DeleteMovieAsync(Arg.Any<int>());
    }
}