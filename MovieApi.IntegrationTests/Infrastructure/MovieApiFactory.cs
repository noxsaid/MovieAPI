using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace MovieApi.IntegrationTests.Infrastructure;

public class MovieApiFactory : WebApplicationFactory<Program>
{
    private readonly TestDatabase _database;

    public MovieApiFactory(TestDatabase database)
    {
        _database = database;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:MovieDatabase"] = _database.ConnectionString
            });
        });
    }
}