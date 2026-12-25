using Kasbi.Foundation.CleanArchitecture.Common;
using Core = Kasbi.Foundation.CleanArchitecture.Contracts.Application.CQRS.Queries;
using global::MediatR;

namespace Kasbi.Foundation.Extensions.MediatR.CQRS.Queries;

public interface IQuery<TResult> : Core.IQuery<TResult>, IRequest<Result<TResult>> { }
