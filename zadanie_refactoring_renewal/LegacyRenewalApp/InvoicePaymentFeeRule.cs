namespace LegacyRenewalApp;

public class InvoicePaymentFeeRule : IPaymentFeeRule
{
    public string Code => "INVOICE";

    public PaymentFeeResult Calculate(decimal amount)
    {
        return new PaymentFeeResult(0m, "invoice payment; ");
    }
}