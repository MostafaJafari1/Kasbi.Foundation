using Kasbi.Foundation.CleanArchitecture.Common;
using Core = Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Commands;
using global::MediatR;

namespace Kasbi.Foundation.Extensions.MediatR.CQRS.Commands;

public interface ICommand : Core.ICommand, IRequest<Result> { }

public interface ICommand<TResult> : Core.ICommand<TResult>, IRequest<Result<TResult>> { }
