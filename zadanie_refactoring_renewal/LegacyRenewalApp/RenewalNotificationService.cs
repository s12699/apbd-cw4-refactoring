namespace LegacyRenewalApp;

public class RenewalNotificationService
{

    private readonly IBillingGateway _billingGateway;

    public RenewalNotificationService(IBillingGateway billingGateway)
    {
        _billingGateway = billingGateway;
    }

    public void SendRenewalInvoiceEmail(string email, string customerName, string planCode, decimal finalAmount)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return;
        }

        string subject = "Subscription renewal invoice";
        string body =
                $"Hello {customerName}, your renewal for plan {planCode} " +
                $"has been prepared. Final amount: {finalAmount:F2}.";

        //LegacyBillingGateway.SendEmail(customer.Email, subject, body);
        _billingGateway.SendEmail(email, subject, body);
        
    }
}