using Xunit;

namespace MovieApi.IntegrationTests.Infrastructure;

public abstract class DatabaseTestBase : IAsyncLifetime
{
    protected TestDatabase Database { get; } = new();

    public Task InitializeAsync()
    {
        return Database.ResetAsync();
    }

    public Task DisposeAsync()
    {
        return Database.ResetAsync();
    }

    // xUnit v3 instead:
    // public ValueTask InitializeAsync() => new(Database.ResetAsync());
    // public ValueTask DisposeAsync() => new(Database.ResetAsync());
}