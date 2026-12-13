using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _subscriptionPlanRepository;
        private readonly IBillingGateway _billingGateway;
        private readonly RenewalRequestValidator _validator = new RenewalRequestValidator();
        private readonly DiscountCalculator _discountCalculator = new DiscountCalculator(new List<IDiscountRule>
        {
            new DiscountSegmentRule(),
            new DiscountTenureRule(),
            new DiscountTeamSizeRule(),
            new DiscountLoyaltyPointsRule()
        });
        private readonly SupportFeeCalculator _supportFeeCalculator = new SupportFeeCalculator();
        private readonly PaymentFeeCalculator _paymentFeeCalculator = new PaymentFeeCalculator(new List<IPaymentFeeRule>
        {
            new CardPaymentFeeRule(),
            new BankTransferPaymentFeeRule(),
            new InvoicePaymentFeeRule(),
            new PayPalPaymentFeeRule()
        });
        private readonly TaxRateCalculator _taxRateCalculator = new TaxRateCalculator();
        private readonly RenewalInvoiceFactory _renewalInvoiceFactory = new RenewalInvoiceFactory();
        
        public SubscriptionRenewalService(ICustomerRepository customerRepository,
            ISubscriptionPlanRepository subscriptionPlanRepository, IBillingGateway billingGateway)
        {
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
            _subscriptionPlanRepository = subscriptionPlanRepository ??
                                          throw new ArgumentNullException(nameof(subscriptionPlanRepository));
            _billingGateway = billingGateway ?? throw new ArgumentNullException(nameof(billingGateway));
        }
        
        public SubscriptionRenewalService() : this(new CustomerRepository(), new SubscriptionPlanRepository(), new LegacyBillingGatewayAdapter())
        {
        }
        
        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            _validator.Validate(customerId, planCode, seatCount, paymentMethod);
            

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();
            

            var customer = _customerRepository.GetById(customerId);
            var plan = _subscriptionPlanRepository.GetByCode(normalizedPlanCode);

            if (!customer.IsActive)
            {
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");
            }

            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;

            var discountContext = new DiscountContext
            {
                Customer = customer,
                Plan = plan,
                SeatCount = seatCount,
                BaseAmount = baseAmount,
                UseLoyaltyPoints = useLoyaltyPoints
            };
            var discountResult = _discountCalculator.Calculate(discountContext);
            decimal discountAmount = discountResult.Amount;
            string notes = discountResult.Note;
            

            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            if (subtotalAfterDiscount < 300m)
            {
                subtotalAfterDiscount = 300m;
                notes += "minimum discounted subtotal applied; ";
            }
            

            decimal supportFee = 0m;
            if (includePremiumSupport)
            {
                supportFee = _supportFeeCalculator.GetFee(normalizedPlanCode);
                notes += "premium support included; ";
            }
            
            var paymentFeeResult =
                _paymentFeeCalculator.Calculate(normalizedPaymentMethod, subtotalAfterDiscount + supportFee);
            decimal paymentFee = paymentFeeResult.Fee;
            notes += paymentFeeResult.Note;
            
            
            decimal taxRate = _taxRateCalculator.GetTaxRate(customer.Country);

            decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;
            

            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }


            /*
            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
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
            */
            var invoice = _renewalInvoiceFactory.Create(
                customerId: customerId,
                customerName: customer.FullName,
                planCode: normalizedPlanCode,
                paymentMethod: normalizedPaymentMethod,
                seatCount: seatCount,
                baseAmount: baseAmount,
                discountAmount: discountAmount,
                supportFee: supportFee,
                paymentFee: paymentFee,
                taxAmount: taxAmount,
                finalAmount: finalAmount,
                notes: notes);

            //LegacyBillingGateway.SaveInvoice(invoice);
            _billingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                //LegacyBillingGateway.SendEmail(customer.Email, subject, body);
                _billingGateway.SendEmail(customer.Email, subject, body);
            }

            return invoice;
        }
        



    }
}
