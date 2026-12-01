using MovieAPI.DTOs;
using MovieAPI.Models;
using MovieAPI.Repositories;

namespace MovieAPI.Endpoints;

public static class MovieEndpoints
{
    public static void MapMovieEndpoints(this WebApplication app)
    {
        app.MapGet("/api/movies", async (MovieRepository repository) =>
        {
            List<Movie> movies = await repository.GetAllMovies();
            
            return Results.Ok("Hej");
        });

        app.MapGet("/api/movies/{id:int}", async (int id, MovieRepository repository) =>
        {
            Movie movie = await repository.GetMovieById(id);
            
            return Results.Ok(movie);
        });

        app.MapPost("/api/movies", async (CreateMovieDto data, MovieRepository repository) =>
        {
            Movie movie = await repository.CreateMovie(data);
            
            return Results.Created("", movie);
        });
    }
}