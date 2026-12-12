namespace LegacyRenewalApp;

public interface IPaymentFeeRule
{
    string Code { get; }
    
    PaymentFeeResult Calculate(decimal amount);
}