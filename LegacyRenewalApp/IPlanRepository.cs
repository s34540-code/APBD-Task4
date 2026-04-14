using LegacyRenewalApp;

public interface IPlanRepository
{
    SubscriptionPlan GetByCode(string code);
}