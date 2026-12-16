namespace Kasbi.Foundation.CleanArchitecture.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message)
    {
    }
}
