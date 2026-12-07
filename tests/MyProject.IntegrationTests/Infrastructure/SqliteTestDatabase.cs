using MediatR;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using MyProject.Application.Common.Interfaces;
using MyProject.Infrastructure.Persistence.Context;
using MyProject.Infrastructure.Persistence.Interceptors;

namespace MyProject.IntegrationTests.Infrastructure;

/// <summary>
/// Disposable in-memory SQLite database with the production model and interceptors,
/// for repository / query-handler tests that don't need the HTTP pipeline.
/// </summary>
public sealed class SqliteTestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    private SqliteTestDatabase(SqliteConnection connection)
    {
        _connection = connection;
    }

    public Mock<ICurrentUserService> CurrentUser { get; } = new();

    public Mock<IPublisher> Publisher { get; } = new();

    public FixedTimeProvider Clock { get; } = new(new DateTimeOffset(2026, 1, 15, 10, 0, 0, TimeSpan.Zero));

    public static async Task<SqliteTestDatabase> CreateAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        await connection.OpenAsync();

        var database = new SqliteTestDatabase(connection);
        database.CurrentUser.SetupGet(u => u.UserId).Returns("test-user");

        await using var context = database.CreateContext();
        await context.Database.EnsureCreatedAsync();

        return database;
    }

    /// <summary>Creates a new context (new unit of work) over the same database.</summary>
    public ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .AddInterceptors(
                new DispatchDomainEventsInterceptor(Publisher.Object),
                new AuditableEntityInterceptor(CurrentUser.Object, Clock))
            .Options;

        return new ApplicationDbContext(options);
    }

    public ValueTask DisposeAsync() => _connection.DisposeAsync();
}

public sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public DateTimeOffset Now { get; set; } = now;

    public override DateTimeOffset GetUtcNow() => Now;
}
