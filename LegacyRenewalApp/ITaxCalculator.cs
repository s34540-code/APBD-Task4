namespace LegacyRenewalApp;

public interface ITaxCalculator
{
    decimal Calculate(Customer customer, decimal taxBase);
}