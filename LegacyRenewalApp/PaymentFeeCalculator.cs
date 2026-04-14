using System;
namespace LegacyRenewalApp;


public class PaymentFeeCalculator
{
    public decimal Calculate(string paymentMethod, decimal amount, ref string notes)
    {
        switch (paymentMethod)
        {
            case "CARD":
                notes += "card payment fee; ";
                return amount * 0.02m;

            case "BANK_TRANSFER":
                notes += "bank transfer fee; ";
                return amount * 0.01m;

            case "PAYPAL":
                notes += "paypal fee; ";
                return amount * 0.035m;

            case "INVOICE":
                notes += "invoice payment; ";
                return 0m;

            default:
                throw new ArgumentException("Unsupported payment method");
        }
    }
}