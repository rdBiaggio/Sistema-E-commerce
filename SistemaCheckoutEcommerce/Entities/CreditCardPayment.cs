using System;
using SistemaCheckoutEcommerce.Entities.Enums;

namespace SistemaCheckoutEcommerce.Entities
{
    public class CreditCardPayment : Payment
    {
        public string NumberCard { get; private set; }
        public double Salary { get; private set; }
        public double Limit { get; private set; }
        public CreditCardPayment(string numberCard, double salary, double amount) : base(amount)
        {
            NumberCard = numberCard;
            Limit = salary * 0.4;
        }

        public override bool Process(double amount)
        {
            if (amount > Limit)
            {
                Console.WriteLine("Pagamento rejeitado: limite insuficiente.");
                Status = PaymentStatus.Rejected;
                return false;
            }
            else
            {
                Console.WriteLine($"Cartão {NumberCard} autorizado! Limite disponível: {Limit-amount}");
                Status = PaymentStatus.Authorized;
                return true;
            }
        }

        public override string PaymentMethodName => "Cartão de Crédito";


    }
}
