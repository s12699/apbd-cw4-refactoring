namespace LegacyRenewalApp;

public class DiscountContext
{
    public Customer Customer { get; init; }
    public SubscriptionPlan Plan { get; init; }
    public int SeatCount { get; init; }
    public decimal BaseAmount { get; init; }
    public bool UseLoyaltyPoints { get; init; }
}