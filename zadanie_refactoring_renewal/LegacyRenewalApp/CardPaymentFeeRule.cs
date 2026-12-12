namespace LegacyRenewalApp;

public class CardPaymentFeeRule : IPaymentFeeRule
{
    public string Code => "CARD";

    public PaymentFeeResult Calculate(decimal amount)
    {
        return new PaymentFeeResult(amount * 0.02m, "card payment fee; ");
    }
}