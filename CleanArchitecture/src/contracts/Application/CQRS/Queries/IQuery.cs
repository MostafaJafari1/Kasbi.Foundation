namespace Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Queries;

public interface IQuery { }

public interface IQuery<TResult> : IQuery { }
