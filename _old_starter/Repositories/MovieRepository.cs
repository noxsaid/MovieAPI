using MovieAPI.DTOs;
using MovieAPI.Models;
using MySqlConnector;

namespace MovieAPI.Repositories;

public class MovieRepository
{
    private readonly string _connectionString;

    public MovieRepository(IConfiguration configuration)
    {
        _connectionString = "Server=localhost;Port=3306;Database=movie_api;User ID=root;Password=kurslosenord;";
    }

    private MySqlConnection CreateConnection()
    {
        return new MySqlConnection(_connectionString);
    }

    public async Task<List<Movie>> GetAllMovies()
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        await using var command = new MySqlCommand("SELECT * FROM movies;", connection);
        await using var reader = await command.ExecuteReaderAsync();

        List<Movie> movies = [];
        while (await reader.ReadAsync())
        {
            movies.Add(new Movie(
                reader.GetInt32("id"),
                reader.GetString("title"),
                reader.GetString("director"),
                reader.GetInt32("release_year")
                ));
        }
        return movies;
    }
    
    public async Task<Movie> GetMovieById(int id)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        await using var command = new MySqlCommand("SELECT * FROM movies WHERE id = @id;", connection);
        command.Parameters.AddWithValue("@id", id);
        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new Movie(
                reader.GetInt32("id"),
                reader.GetString("title"),
                reader.GetString("director"),
                reader.GetInt32("release_year"));
        }

        return null;
    }

    public async Task<Movie> CreateMovie(CreateMovieDto data)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        await using var command = new MySqlCommand("""
                                                   INSERT INTO movies (title, director, release_year) 
                                                   VALUES (@title, @director, @release_year);
                                                   """
            , connection);
        command.Parameters.AddWithValue("@title", data.Title);
        command.Parameters.AddWithValue("@director", data.Director);
        command.Parameters.AddWithValue("@release_year", data.ReleaseYear);
        
        await command.ExecuteNonQueryAsync();
        
        int id = checked((int)command.LastInsertedId);

        return new Movie(
            id,
            data.Title,
            data.Director,
            data.ReleaseYear
        );
    }
}