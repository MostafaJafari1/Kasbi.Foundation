namespace Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Commands;

public interface ICommandBase { }

public interface ICommand : ICommandBase { }

public interface ICommand<TResult> : ICommandBase { }
