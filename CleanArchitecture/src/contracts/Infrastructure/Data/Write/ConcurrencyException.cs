namespace Kasbi.Foundation.CleanArchitecture.Contracts.Infrastructure.Data.Write;

public sealed class ConcurrencyException(string message, Exception innerException)
    : Exception(message, innerException)
{
}
