using System.Collections.Generic;

namespace LegacyRenewalApp;

public class DiscountCalculator
{

    private readonly IEnumerable<IDiscountRule> _rules;

    public DiscountCalculator(IEnumerable<IDiscountRule> rules)
    {
        _rules = rules;
    }
    
    public DiscountResult Calculate(DiscountContext context)
    {
        decimal totalAmount = 0m;
        string notes = string.Empty;

        foreach (var rule in _rules)
        {
            var result = rule.Calculate(context);
            if (result != null)
            {
                totalAmount += result.Amount;
                notes += result.Note;
            }
        }

        return new DiscountResult(totalAmount, notes);
    }
}