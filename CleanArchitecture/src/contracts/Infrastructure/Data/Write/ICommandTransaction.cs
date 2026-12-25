namespace Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;

/// <summary>Disposal must roll back an uncommitted transaction and release its resources, independently of request cancellation.</summary>
public interface ICommandTransaction : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken);
}
