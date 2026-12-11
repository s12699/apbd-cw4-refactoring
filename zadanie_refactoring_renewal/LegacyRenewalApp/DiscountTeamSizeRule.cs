namespace LegacyRenewalApp;

public class DiscountTeamSizeRule : IDiscountRule
{
    public DiscountResult Calculate(DiscountContext context)
    {
        if (context.SeatCount >= 50)
        {
            return new DiscountResult(context.BaseAmount * 0.12m, "large team discount; ");
        }
        if (context.SeatCount >= 20)
        {
            return new DiscountResult(context.BaseAmount * 0.08m, "medium team discount; ");
        }
        if (context.SeatCount >= 10)
        {
            return new DiscountResult(context.BaseAmount * 0.04m, "small team discount; ");
        }

        return null;
    }
}