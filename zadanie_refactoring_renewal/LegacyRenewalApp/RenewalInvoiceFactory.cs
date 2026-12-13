using System;

namespace LegacyRenewalApp;

public class RenewalInvoiceFactory
{

    public RenewalInvoice Create(
        int customerId,
        string customerName,
        string planCode,
        string paymentMethod,
        int seatCount,
        decimal baseAmount,
        decimal discountAmount,
        decimal supportFee,
        decimal paymentFee,
        decimal taxAmount,
        decimal finalAmount,
        string notes)
    {
        return new RenewalInvoice()
        {
            
            InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{planCode}",
            CustomerName = customerName,
            PlanCode = planCode,
            PaymentMethod = paymentMethod,
            SeatCount = seatCount,
            BaseAmount = RoundMoney(baseAmount),
            DiscountAmount = RoundMoney(discountAmount),
            SupportFee = RoundMoney(supportFee),
            PaymentFee = RoundMoney(paymentFee),
            TaxAmount = RoundMoney(taxAmount),
            FinalAmount = RoundMoney(finalAmount),
            Notes = notes.Trim(),
            GeneratedAt = DateTime.UtcNow
        };
        
    }
    
    private static decimal RoundMoney(decimal amount)
    {
        return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }
}