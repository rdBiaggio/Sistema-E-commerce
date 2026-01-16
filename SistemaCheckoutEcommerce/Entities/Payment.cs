using System;
using SistemaCheckoutEcommerce.Entities.Enums;
using SistemaCheckoutEcommerce.Services;

namespace SistemaCheckoutEcommerce.Entities
{
    public abstract class Payment : IPaymentProcessor
    {
        public Guid Id { get; private set; }
        public DateTime Moment { get; private set; }
        public double Amount { get; protected set; }
        public PaymentStatus Status { get; protected set; }

        public Payment(double amount)
        {
            Id = Guid.NewGuid();
            Moment = DateTime.Now;
            Amount = amount;
            Status = PaymentStatus.Pending;
        }

        public abstract string PaymentMethodName { get; }
        public abstract bool Process(double amount);
    }
}
