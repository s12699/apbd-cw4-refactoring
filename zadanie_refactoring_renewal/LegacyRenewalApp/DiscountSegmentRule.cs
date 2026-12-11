namespace LegacyRenewalApp;

public class DiscountSegmentRule : IDiscountRule
{

    public DiscountResult Calculate(DiscountContext context)
    {
        if (context.Customer.Segment == "Silver")
        {
            return new DiscountResult(context.BaseAmount * 0.05m, "silver discount; ");
        }
        if (context.Customer.Segment == "Gold")
        {
            return new DiscountResult(context.BaseAmount * 0.10m, "gold discount; ");
        }
        if (context.Customer.Segment == "Platinum")
        {
            return new DiscountResult (context.BaseAmount * 0.15m, "platinum discount; ");
        }
        if (context.Customer.Segment == "Education" && context.Plan.IsEducationEligible)
        {
            return new DiscountResult(context.BaseAmount * 0.20m,"education discount; ");
        }

        return null;
    }
    
}