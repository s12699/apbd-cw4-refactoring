namespace LegacyRenewalApp;

public class PayPalPaymentFeeRule : IPaymentFeeRule
{

    public string Code => "PAYPAL";

    public PaymentFeeResult Calculate(decimal amount)
    {
        return new PaymentFeeResult(amount * 0.035m, "paypal fee; ");
    }
}