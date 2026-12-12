using System;
using System.Collections.Generic;

namespace LegacyRenewalApp;

public class PaymentFeeCalculator
{

    private readonly IEnumerable<IPaymentFeeRule> _rules;

    public PaymentFeeCalculator(IEnumerable<IPaymentFeeRule> rule)
    {
        _rules = rule;
    }

    public PaymentFeeResult Calculate(string paymentMethod, decimal amount)
    {
        foreach (var rule in _rules)
        {
            if (rule.Code == paymentMethod)
            {
                return rule.Calculate(amount);
            }
        }

        throw new ArgumentException("Unsupported payment method");
    }
}