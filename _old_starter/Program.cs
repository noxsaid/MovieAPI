using MovieAPI.Repositories;
using MovieAPI.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<MovieRepository>();

var app = builder.Build();

app.MapMovieEndpoints();

app.Run();
