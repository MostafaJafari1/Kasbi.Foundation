using Kasbi.Foundation.CleanArchitecture.Domain.Exceptions;

namespace Kasbi.Foundation.CleanArchitecture.Domain.Rules;

public static class Check
{
    public static void Rule(IBusinessRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);

        if (rule.IsBroken())
            throw new BusinessRuleValidationException(rule);
    }
}