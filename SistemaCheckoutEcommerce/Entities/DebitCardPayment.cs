using SistemaCheckoutEcommerce.Entities.Enums;
using SistemaCheckoutEcommerce.Entities.Exceptions;

namespace SistemaCheckoutEcommerce.Entities
{
    public class DebitCardPayment : Payment
    {
        public string NumberCard { get; set; }
        public double Balance { get; set; }

        public DebitCardPayment(string numberCard, double balance, double amount, int id) : base(amount, id)
        {
            NumberCard = numberCard;
            Balance = balance;
        }

        public override string PaymentMethodName => "Cartão de Débito";

        public override bool Process(double amount)
        {
            if (amount > Balance)
                throw new InsufficientFundsException("Saldo insufiente para completar a transação.");

            Status = PaymentStatus.Authorized;
            return true;
        }
    }
}
