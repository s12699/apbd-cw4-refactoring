namespace LegacyRenewalApp;

public interface IDiscountRule
{
    DiscountResult? Calculate(DiscountContext context);
}