using System.Data;
using Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Read;
using Microsoft.Data.Sqlite;
using Xunit;

namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Tests;

public sealed class SqlReadTests
{
    [Fact]
    public async Task Connection_factory_creates_independent_open_connections()
    {
        var connectionString = $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared;Pooling=False";
        var factory = new SqlConnectionFactory(SqliteFactory.Instance, connectionString);

        await using var first = await factory.OpenConnectionAsync();
        await using var second = await factory.OpenConnectionAsync();
        Assert.NotSame(first, second);
        Assert.Equal(ConnectionState.Open, first.State);
        Assert.Equal(ConnectionState.Open, second.State);

        await using var command = first.CreateCommand();
        command.CommandText = "CREATE TABLE Trips (Id INTEGER); INSERT INTO Trips VALUES (1), (2);";
        await command.ExecuteNonQueryAsync();

        await using var query = second.CreateCommand();
        query.CommandText = "SELECT COUNT(*) FROM Trips WHERE Id >= @Min";
        var parameter = query.CreateParameter();
        parameter.ParameterName = "@Min";
        parameter.Value = 2;
        query.Parameters.Add(parameter);
        Assert.Equal(1L, await query.ExecuteScalarAsync());
    }

    [Fact]
    public async Task Connection_factory_honors_cancellation()
    {
        var factory = new SqlConnectionFactory(SqliteFactory.Instance, "Data Source=:memory:");
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => factory.OpenConnectionAsync(cancellation.Token));
    }
}
