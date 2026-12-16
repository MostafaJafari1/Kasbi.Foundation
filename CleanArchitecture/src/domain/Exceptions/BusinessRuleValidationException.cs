using Kasbi.Foundation.CleanArchitecture.Domain.Rules;

namespace Kasbi.Foundation.CleanArchitecture.Domain.Exceptions;

public sealed class BusinessRuleValidationException : DomainException
{
    public BusinessRuleValidationException(IBusinessRule rule)
        : base(
            (rule ?? throw new ArgumentNullException(nameof(rule))).Code,
            rule.Message)
    {
    }
}