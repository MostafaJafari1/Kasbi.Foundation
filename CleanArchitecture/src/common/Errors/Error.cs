namespace Kasbi.Foundation.CleanArchitecture.Common.Errors;

public sealed record Error
{
    public static readonly Error None = new();

    public string Code { get; }

    public string Message { get; }

    public ErrorType Type { get; }

    private Error()
    {
        Code = string.Empty;
        Message = string.Empty;
        Type = ErrorType.Failure;
    }

    public Error(string code, string message, ErrorType type)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        if (!Enum.IsDefined(type))
            throw new ArgumentOutOfRangeException(nameof(type));

        Code = code;
        Message = message;
        Type = type;
    }

    public static Error Failure(string code, string message)
        => new(code, message, ErrorType.Failure);

    public static Error Validation(string code, string message)
        => new(code, message, ErrorType.Validation);

    public static Error NotFound(string code, string message)
        => new(code, message, ErrorType.NotFound);

    public static Error Unauthorized(string code, string message)
        => new(code, message, ErrorType.Unauthorized);

    public static Error Conflict(string code, string message)
        => new(code, message, ErrorType.Conflict);

    public static Error Forbidden(string code, string message)
        => new(code, message, ErrorType.Forbidden);

    public void Deconstruct(out string code, out string message, out ErrorType type)
        => (code, message, type) = (Code, Message, Type);
}
