using Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;
using Kasbi.Foundation.CleanArchitecture.Domain.Events;
using Kasbi.Foundation.CleanArchitecture.Domain.Primitives.AggregateRoots;
using Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Write;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Tests;

public sealed class PersistenceTests
{
    [Fact]
    public async Task Repository_tracks_aggregate_and_preserves_creation_audit()
    {
        await using var connection = await OpenDatabaseAsync();
        var clock = new TestClock();
        var user = new TestUser { UserId = "creator" };
        await using var context = CreateContext(connection, clock, user);
        var repository = new BaseCommandRepository<TestContext, Trip, long>(context);
        var unit = new EfUnitOfWork<TestContext>(context);
        var trip = new Trip(101, "first");
        await repository.AddAsync(trip);
        await unit.SaveChangesAsync();
        var createdAt = clock.Now;
        Assert.Equal(createdAt, trip.CreatedAt);
        Assert.Equal("creator", trip.CreatedBy);
        Assert.Null(trip.LastModifiedAt);
        context.ChangeTracker.Clear();

        var loaded = Assert.IsType<Trip>(await repository.GetByIdAsync(101));
        clock.Now = clock.Now.AddHours(1);
        user.UserId = "editor";
        loaded.Rename("second");
        await unit.SaveChangesAsync();
        Assert.Equal(createdAt, loaded.CreatedAt);
        Assert.Equal("creator", loaded.CreatedBy);
        Assert.Equal(clock.Now, loaded.LastModifiedAt);
        Assert.Equal("editor", loaded.LastModifiedBy);

        context.ChangeTracker.Clear();
        var persisted = Assert.IsType<Trip>(await repository.GetByIdAsync(101));
        Assert.Equal("second", persisted.Name);
        Assert.Equal("editor", persisted.LastModifiedBy);
        repository.Remove(persisted);
        await unit.SaveChangesAsync();
        Assert.Null(await repository.GetByIdAsync(101));
    }

    [Fact]
    public async Task Transaction_commit_saves_and_uncommitted_disposal_rolls_back()
    {
        await using var connection = await OpenDatabaseAsync();
        await using var context = CreateContext(connection);
        var repository = new BaseCommandRepository<TestContext, Trip, long>(context);
        var factory = new EfCommandTransactionFactory<TestContext>(context);

        await using (var transaction = await factory.BeginAsync(default))
        {
            await repository.AddAsync(new Trip(1, "committed"));
            await transaction.CommitAsync(default);
        }

        await using (var transaction = await factory.BeginAsync(default))
        {
            await repository.AddAsync(new Trip(2, "rolled back"));
            await new EfUnitOfWork<TestContext>(context).SaveChangesAsync();
        }

        Assert.NotNull(await repository.GetByIdAsync(1));
        Assert.Null(await repository.GetByIdAsync(2));
    }

    [Fact]
    public async Task Concurrent_update_raises_foundation_exception()
    {
        await using var connection = await OpenDatabaseAsync();
        await using var first = CreateContext(connection);
        await using var second = CreateContext(connection);
        first.Trips.Add(new Trip(3, "original"));
        await first.SaveChangesAsync();

        var competing = await second.Trips.SingleAsync();
        (await first.Trips.SingleAsync()).Rename("winner");
        await first.SaveChangesAsync();
        competing.Rename("loser");

        await Assert.ThrowsAsync<ConcurrencyException>(
            () => new EfUnitOfWork<TestContext>(second).SaveChangesAsync());
    }

    [Fact]
    public async Task Domain_events_are_retained_until_explicit_acknowledgement()
    {
        await using var connection = await OpenDatabaseAsync();
        await using var context = CreateContext(connection);
        var trip = new Trip(4, "original");
        context.Trips.Add(trip);
        trip.Rename("first");
        var collector = new EfDomainEventCollector<TestContext>(context);
        var batch = collector.Capture();
        Assert.Single(batch.Events);
        trip.Rename("second");
        Assert.Throws<InvalidOperationException>(batch.Acknowledge);
        Assert.Equal(2, trip.DomainEvents.Count);
        var latest = collector.Capture();
        await context.SaveChangesAsync();
        latest.Acknowledge();
        Assert.Empty(trip.DomainEvents);
    }

    [Fact]
    public async Task Repository_respects_global_query_filters()
    {
        await using var connection = await OpenDatabaseAsync();
        await using var context = CreateContext(connection);
        var trip = new Trip(5, "hidden");
        trip.Hide();
        context.Trips.Add(trip);
        await context.SaveChangesAsync();
        var repository = new BaseCommandRepository<TestContext, Trip, long>(context);
        Assert.Null(await repository.GetByIdAsync(5));
    }

    private static async Task<SqliteConnection> OpenDatabaseAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        await using var context = CreateContext(connection);
        await context.Database.EnsureCreatedAsync();
        return connection;
    }

    private static TestContext CreateContext(SqliteConnection connection,
        TestClock? clock = null, TestUser? user = null)
        => new(new DbContextOptionsBuilder<TestContext>()
            .UseSqlite(connection)
            .AddInterceptors(new AuditSaveChangesInterceptor(clock ?? new TestClock(), user ?? new TestUser()))
            .Options);

    private sealed class TestClock : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
    }

    private sealed class TestUser : ICurrentUserAccessor
    {
        public string? UserId { get; set; }
    }

    private sealed class TestContext(DbContextOptions<TestContext> options) : BaseCommandDbContext(options)
    {
        public DbSet<Trip> Trips => Set<Trip>();

        protected override void ConfigureModel(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Trip>().HasKey(trip => trip.Id);
            modelBuilder.Entity<Trip>().Property(trip => trip.Version).IsConcurrencyToken();
            modelBuilder.Entity<Trip>().HasQueryFilter(trip => !trip.Hidden);
        }
    }

    private sealed class Trip(long id, string name) : AuditableAggregateRoot<long>(id)
    {
        public string Name { get; private set; } = name;
        public int Version { get; private set; }
        public bool Hidden { get; private set; }

        public void Rename(string value)
        {
            Name = value;
            Version++;
            AddDomainEvent(new TripRenamed());
        }

        public void Hide() => Hidden = true;
    }

    private sealed record TripRenamed : DomainEvent;
}
