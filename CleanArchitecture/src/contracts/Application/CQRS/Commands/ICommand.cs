namespace Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Commands;

public interface ICommand { }

public interface ICommand<TResult> : ICommand { }
