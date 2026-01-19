using SistemaCheckoutEcommerce.Entities.Enums;
using SistemaCheckoutEcommerce.Entities.Exceptions;

namespace SistemaCheckoutEcommerce.Entities
{
    public class CreditCardPayment : Payment
    {
        public string NumberCard { get; private set; }
        public double Salary { get; private set; }
        public double Limit { get; private set; }
        public CreditCardPayment(string numberCard, double salary, double amount, int id) : base(amount, id)
        {
            NumberCard = numberCard;
            Limit = salary * 0.4;
        }

        public override bool Process(double amount)
        {

            if (amount > Limit)
                throw new InsufficientFundsException("Limite insufiente para completar a transação.");

            Status = PaymentStatus.Authorized;
            return true;
        }
        public override string PaymentMethodName => "Cartão de Crédito";
    }
}
