using FluentValidation;
using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using global::MediatR;

namespace Kasbi.Foundation.Extensions.MediatR.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : Result, IResultFactory<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var errors = new List<Error>();

        foreach (var validator in validators)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var validation = await validator.ValidateAsync(
                new ValidationContext<TRequest>(request), cancellationToken).ConfigureAwait(false);

            foreach (var failure in validation.Errors)
            {
                if (failure is null)
                    continue;

                var code = string.IsNullOrWhiteSpace(failure.ErrorCode)
                    ? "Validation.Invalid"
                    : failure.ErrorCode;

                if (!string.IsNullOrWhiteSpace(failure.PropertyName))
                    code = $"{failure.PropertyName}.{code}";

                var message = string.IsNullOrWhiteSpace(failure.ErrorMessage)
                    ? "Validation failed."
                    : failure.ErrorMessage;

                errors.Add(Error.Validation(code, message));
            }
        }

        cancellationToken.ThrowIfCancellationRequested();

        return errors.Count == 0
            ? await next().ConfigureAwait(false)
            : TResponse.CreateFailure(errors);
    }
}
