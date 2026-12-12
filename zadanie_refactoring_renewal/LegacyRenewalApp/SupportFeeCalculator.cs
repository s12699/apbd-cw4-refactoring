namespace LegacyRenewalApp;

public class SupportFeeCalculator
{
    public decimal GetFee(string planCode)
    {
        if (planCode == "START")
        {
            return 250m;
        }
        if (planCode == "PRO")
        {
            return 400m;
        }
        if (planCode == "ENTERPRISE")
        {
            return 700m;
        }

        return 0m;
    }
}