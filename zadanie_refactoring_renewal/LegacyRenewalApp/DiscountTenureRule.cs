namespace LegacyRenewalApp;

public class DiscountTenureRule : IDiscountRule
{
    
    public DiscountResult Calculate(DiscountContext context)
    {
        if (context.Customer.YearsWithCompany >= 5)
        {
            return new DiscountResult(context.BaseAmount * 0.07m, "long-term loyalty discount; ");
        }
        else if (context.Customer.YearsWithCompany >= 2)
        {
            return new DiscountResult(context.BaseAmount * 0.03m, "basic loyalty discount; ");
        }

        return null;
    }


}