namespace LegacyRenewalApp;

public class DiscountResult
{
    public decimal Amount { get; }
    public string Note { get; }

    public DiscountResult(decimal amount, string note)
    {
        Amount = amount;
        Note = note;
    }
}