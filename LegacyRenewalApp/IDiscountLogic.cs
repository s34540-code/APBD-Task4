namespace LegacyRenewalApp;

public interface IDiscountLogic
{
    decimal Apply(Customer customer, SubscriptionPlan plan, int seatCount, 
        decimal baseAmount, ref string notes);
}