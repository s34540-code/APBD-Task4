using System;

namespace LegacyRenewalApp
{
    public class RenewalInvoiceCreator
    {
        public RenewalInvoice Create(
            int customerId,
            string normalizedPlanCode,
            string normalizedPaymentMethod,
            Customer customer,
            int seatCount,
            decimal baseAmount,
            decimal discountAmount,
            decimal supportFee,
            decimal paymentFee,
            decimal taxAmount,
            decimal finalAmount,
            string notes)
        {
            var now = DateTime.UtcNow;

            return new RenewalInvoice
            {
                InvoiceNumber = $"INV-{now:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,

                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),

                Notes = (notes ?? string.Empty).Trim(),
                GeneratedAt = now
            };
        }
    }
}