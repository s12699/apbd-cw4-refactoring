namespace LegacyRenewalApp;

public class DiscountLoyaltyPointsRule : IDiscountRule
{
    public DiscountResult Calculate(DiscountContext context)
    {
        if (context.UseLoyaltyPoints && context.Customer.LoyaltyPoints > 0)
        {
            int pointsToUse = context.Customer.LoyaltyPoints > 200 ? 200 : context.Customer.LoyaltyPoints;
            
            return new DiscountResult(pointsToUse, $"loyalty points used: {pointsToUse}; ");
        }
        return null;
    }
}