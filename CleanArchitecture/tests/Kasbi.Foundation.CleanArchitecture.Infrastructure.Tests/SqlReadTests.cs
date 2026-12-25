using Kasbi.Foundation.CleanArchitecture.Infrastructure.Data.Sql.Read;
using Microsoft.Data.Sqlite;
using Xunit;

namespace Kasbi.Foundation.CleanArchitecture.Infrastructure.Tests;

public sealed class SqlReadTests
{
    [Fact]
    public async Task Query_executor_buffers_parameterized_results()
    {
        var connectionString = $"Data Source={Guid.NewGuid():N};Mode=Memory;Cache=Shared;Pooling=False";
        await using var keeper = new SqliteConnection(connectionString);
        await keeper.OpenAsync();
        await using var command = keeper.CreateCommand();
        command.CommandText = "CREATE TABLE Trips (Id INTEGER); INSERT INTO Trips VALUES (1), (2);";
        await command.ExecuteNonQueryAsync();

        var executor = new SqlQueryExecutor(new SqlConnectionFactory(SqliteFactory.Instance, connectionString));
        var ids = await executor.QueryAsync<long>(
            "SELECT Id FROM Trips WHERE Id >= @Min ORDER BY Id", new { Min = 2 });
        Assert.Equal(new long[] { 2 }, ids);
        var missing = await executor.QuerySingleOrDefaultAsync<long?>(
            "SELECT Id FROM Trips WHERE Id = @Id", new { Id = 3 });
        Assert.Null(missing);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => executor.QueryAsync<long>("SELECT Id FROM Trips", cancellationToken: cancellation.Token));
    }
}
