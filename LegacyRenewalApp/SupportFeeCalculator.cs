using System;
namespace LegacyRenewalApp;

public class SupportFeeCalculator
{
    public decimal Calculate(string planCode, bool includePremiumSupport)
    {
        if (!includePremiumSupport)
            return 0m;

        switch (planCode)
        {
            case "START":
                return 250m;

            case "PRO":
                return 400m;

            case "ENTERPRISE":
                return 700m;

            default:
                return 0m;
        }
    }
}