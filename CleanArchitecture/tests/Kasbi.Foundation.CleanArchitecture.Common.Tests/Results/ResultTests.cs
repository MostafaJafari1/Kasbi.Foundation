using Kasbi.Foundation.CleanArchitecture.Common;
using Kasbi.Foundation.CleanArchitecture.Common.Errors;
using Xunit;

namespace Kasbi.Foundation.CleanArchitecture.Common.Tests.Results;

public sealed class ResultTests
{
    [Fact]
    public void Success_ContainsValueAndNoErrors()
    {
        Result<int> result = 42;

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal(42, result.Value);
        Assert.Equal(Error.None, result.Error);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Failure_ContainsErrorAndRejectsValueAccess()
    {
        var error = Error.NotFound("Trip.NotFound", "Trip not found.");
        Result<int> result = error;

        Assert.True(result.IsFailure);
        Assert.False(result.IsSuccess);
        Assert.Equal(error, result.Error);
        Assert.Equal(new[] { error }, result.Errors);
        Assert.Throws<InvalidOperationException>(() => _ = result.Value);
    }

    [Fact]
    public void Failure_SnapshotsAndProtectsErrorList()
    {
        var error = Error.Validation("Trip.Invalid", "Invalid trip.");
        var other = Error.Conflict("Trip.Conflict", "Trip conflict.");
        var errors = new List<Error> { error, other };

        Result<int> result = errors;
        errors.Clear();

        Assert.Equal(new[] { error, other }, result.Errors);
        Assert.Throws<NotSupportedException>(() => ((IList<Error>)result.Errors).Clear());
    }

    [Fact]
    public void Failure_RejectsEmptyNoneAndNullErrors()
    {
        Assert.Throws<ArgumentException>(() => Result<int>.Failure(Array.Empty<Error>()));
        Assert.Throws<ArgumentException>(() => Result<int>.Failure(Error.None));
        Assert.Throws<ArgumentException>(() => Result<int>.Failure(new[] { Error.Failure("X", "Message"), Error.None }));
        Assert.Throws<ArgumentException>(() => Result<int>.Failure(new Error[] { null! }));
        Assert.Throws<ArgumentNullException>(() => Result<int>.Failure((Error)null!));
        Assert.Throws<ArgumentNullException>(() => Result<int>.Failure((IReadOnlyList<Error>)null!));
    }

    [Fact]
    public void Success_AllowsExplicitNullableValue()
    {
        var result = Result<string?>.Success(null);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Error_ValidatesCodeMessageAndType()
    {
        Assert.Throws<ArgumentException>(() => Error.Failure(" ", "Message"));
        Assert.Throws<ArgumentException>(() => Error.Failure("Code", " "));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Error("Code", "Message", (ErrorType)100));
        Assert.Equal(ErrorType.Forbidden, Error.Forbidden("Access.Forbidden", "Forbidden").Type);
        Assert.Equal(ErrorType.Unauthorized, Error.Unauthorized("Access.Unauthorized", "Unauthorized").Type);
    }

    [Fact]
    public void NonGenericResult_ContainsNoValueAndPreservesFailure()
    {
        var success = Result.Success();
        var error = Error.Conflict("Trip.Conflict", "Trip conflict.");
        Result failure = error;

        Assert.True(success.IsSuccess);
        Assert.Empty(success.Errors);
        Assert.Equal(Error.None, success.Error);
        Assert.True(failure.IsFailure);
        Assert.Equal(error, failure.Error);
        Assert.Throws<ArgumentException>(() => Result.Failure(Error.None));
        Assert.Throws<ArgumentException>(() => Result.Failure(Array.Empty<Error>()));
    }

    [Fact]
    public void GenericResult_CanBeUsedAsNonGenericResult()
    {
        Result<int> typed = 42;
        Result result = typed;

        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
        Assert.Equal(42, typed.Value);
    }

    [Fact]
    public void ResultFactory_CreatesTheCorrectResultType()
    {
        var error = Error.Validation("Trip.Invalid", "Invalid trip.");

        Assert.Equal(error, Failure<Result>(error).Error);
        Assert.Equal(error, Failure<Result<int>>(error).Error);
    }

    private static TResponse Failure<TResponse>(Error error)
        where TResponse : Result, IResultFactory<TResponse>
        => TResponse.CreateFailure(new[] { error });
}
