using Kasbi.Foundation.CleanArchitecture.Common.Errors;

namespace Kasbi.Foundation.CleanArchitecture.Common;

public sealed class Result<T> : Result, IResultFactory<Result<T>>
{
    private readonly T? _value;

    private Result(T? value, bool isSuccess, IReadOnlyList<Error> errors)
        : base(isSuccess, errors)
    {
        _value = value;
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("A failed result does not have a value.");

    public static Result<T> Success(T value)
        => new(value, true, Array.Empty<Error>());

    public new static Result<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return Failure(new[] { error });
    }

    public new static Result<T> Failure(IReadOnlyList<Error> errors)
        => new(default, false, errors);

    static Result<T> IResultFactory<Result<T>>.CreateFailure(IReadOnlyList<Error> errors)
        => Failure(errors);

    public static implicit operator Result<T>(T value)
        => Success(value);

    public static implicit operator Result<T>(Error error)
        => Failure(error);

    public static implicit operator Result<T>(List<Error> errors)
        => Failure(errors);
}
