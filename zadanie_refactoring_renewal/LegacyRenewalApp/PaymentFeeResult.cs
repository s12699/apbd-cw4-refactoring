namespace LegacyRenewalApp;

public class PaymentFeeResult
{
    public decimal Fee { get; }
    public string Note { get; }

    public PaymentFeeResult(decimal fee, string note)
    {
        Fee = fee;
        Note = note;
    }
    
}