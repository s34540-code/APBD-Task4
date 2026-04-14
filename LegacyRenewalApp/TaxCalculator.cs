namespace LegacyRenewalApp;

public class TaxCalculator : ITaxCalculator
{
    public decimal Calculate(Customer customer, decimal taxBase)
    {
        
        decimal rate;

        switch (customer.Country)
        {
            case "Poland":
                rate = 0.23m;
                break;

            case "Germany":
                rate = 0.19m;
                break;

            case "Czech Republic":
                rate = 0.21m;
                break;

            case "Norway":
                rate = 0.25m;
                break;

            default:
                rate = 0.20m;
                break;
        }

        return taxBase * rate;
    }
}