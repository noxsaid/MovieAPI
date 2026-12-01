namespace MovieAPI.Models;

public record Movie(
    int Id,
    string Title,
    string Director,
    int ReleaseYear
    );