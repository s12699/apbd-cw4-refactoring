namespace LegacyRenewalApp;

public class BankTransferPaymentFeeRule : IPaymentFeeRule
{
    public string Code => "BANK_TRANSFER";

    public PaymentFeeResult Calculate(decimal amount)
    {
        return new PaymentFeeResult(amount * 0.01m, "bank transfer fee; ");
    }

}