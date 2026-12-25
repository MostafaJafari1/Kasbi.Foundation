namespace Kasbi.Foundation.Extensions.MediatR.Transactions;

/// <summary>Disposal must roll back an uncommitted transaction and release its resources, independently of request cancellation.</summary>
public interface ICommandTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken);
}
