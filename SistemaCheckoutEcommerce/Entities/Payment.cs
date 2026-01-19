using SistemaCheckoutEcommerce.Entities.Enums;
using SistemaCheckoutEcommerce.Services;

namespace SistemaCheckoutEcommerce.Entities
{
    public abstract class Payment : IPaymentProcessor
    {
        private static int _idCounter = 1;
        public int Id { get; private set; }
        public double Amount { get; protected set; }
        public PaymentStatus Status { get; protected set; }

        protected Payment(double amount)
        {
            Id = ++_idCounter;
            Amount = amount;
            Status = PaymentStatus.Pending;
        }
        public Payment(double amount, int id)
        {
            Id = id;
            Amount = amount;
            Status = PaymentStatus.Pending;
        }

        public abstract string PaymentMethodName { get; }
        public abstract bool Process(double amount);
    }
}
