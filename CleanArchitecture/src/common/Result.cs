using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using ResultError = Kasbi.Foundation.CleanArchitecture.Common.Errors.Error;

namespace Kasbi.Foundation.CleanArchitecture.Common;

public class Result : IResultFactory<Result>
{
    private protected Result(bool isSuccess, IReadOnlyList<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        var snapshot = errors.ToArray();

        if (isSuccess)
        {
            if (snapshot.Length != 0)
                throw new ArgumentException("A successful result cannot contain errors.", nameof(errors));

            Errors = Array.Empty<Error>();
        }
        else
        {
            if (snapshot.Length == 0 || snapshot.Any(error => error is null || error == ResultError.None))
                throw new ArgumentException("A failed result must contain at least one valid error.", nameof(errors));

            Errors = Array.AsReadOnly(snapshot);
        }

        IsSuccess = isSuccess;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public Error Error => IsSuccess ? ResultError.None : Errors[0];

    public IReadOnlyList<Error> Errors { get; }

    public static Result Success()
        => new(true, Array.Empty<Error>());

    public static Result Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return Failure(new[] { error });
    }

    public static Result Failure(IReadOnlyList<Error> errors)
        => new(false, errors);

    static Result IResultFactory<Result>.CreateFailure(IReadOnlyList<Error> errors)
        => Failure(errors);

    public static implicit operator Result(Error error)
        => Failure(error);

    public static implicit operator Result(List<Error> errors)
        => Failure(errors);
}
