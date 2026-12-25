using Error = Kasbi.Foundation.CleanArchitecture.Common.Errors.Error;

namespace Kasbi.Foundation.CleanArchitecture.Common;

public sealed class Result<T>
{
    private static readonly Error NoError = global::Kasbi.Foundation.CleanArchitecture.Common.Errors.Error.None;
    private readonly T? _value;

    private Result(T? value, bool isSuccess, IReadOnlyList<Error> errors)
    {
        _value = value;
        IsSuccess = isSuccess;
        Errors = errors;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("A failed result does not have a value.");

    public Error Error => IsSuccess ? NoError : Errors[0];

    public IReadOnlyList<Error> Errors { get; }

    public static Result<T> Success(T value)
        => new(value, true, Array.Empty<Error>());

    public static Result<T> Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        return Failure(new[] { error });
    }

    public static Result<T> Failure(IReadOnlyList<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);

        var snapshot = errors.ToArray();

        if (snapshot.Length == 0 || snapshot.Any(error => error is null || error == NoError))
            throw new ArgumentException("A failed result must contain at least one valid error.", nameof(errors));

        return new(default, false, Array.AsReadOnly(snapshot));
    }

    public static implicit operator Result<T>(T value)
        => Success(value);

    public static implicit operator Result<T>(Error error)
        => Failure(error);

    public static implicit operator Result<T>(List<Error> errors)
        => Failure(errors);
}
