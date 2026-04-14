using System.Collections.Generic;

namespace LegacyRenewalApp;

public class DiscountCalculator
{
    private readonly List<IDiscountLogic> discountLogics;

    public DiscountCalculator()
    {
        discountLogics = new List<IDiscountLogic>{
            new SegmentDiscountLogic(),
            new YearDiscountLogic(),
            new SeatDiscountLogic(),
            new LoyaltyPointsDiscountLogic()
            
        };
    }
    public decimal Calculate(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, ref string notes)
    {
        decimal total = 0;

        foreach (var logic in discountLogics)
        {
            total += logic.Apply(customer, plan, seatCount, baseAmount, ref notes);
        }

        return total;
    }
}