using Kasbi.Foundation.CleanArchitecture.Common.Errors;

namespace Kasbi.Foundation.CleanArchitecture.Common;

public interface IResultFactory<TSelf> where TSelf : Result
{
    static abstract TSelf CreateFailure(IReadOnlyList<Error> errors);
}
