using System;
namespace LegacyRenewalApp;


public class LoyaltyPointsDiscountLogic:IDiscountLogic
{
    public decimal Apply(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, ref string notes)
    {
        if (customer.LoyaltyPoints <= 0)
            return 0m;

        int pointsToUse = customer.LoyaltyPoints > 200 ? 200 : customer.LoyaltyPoints;

        notes += $"loyalty points used: {pointsToUse}; ";

        return pointsToUse;
    }
}