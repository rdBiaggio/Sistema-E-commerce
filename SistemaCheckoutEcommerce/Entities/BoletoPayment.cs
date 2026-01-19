using System;
using SistemaCheckoutEcommerce.Entities.Enums;

namespace SistemaCheckoutEcommerce.Entities
{
    public class BoletoPayment : Payment
    {
        public string BarCode { get; private set; }
        public DateTime Expirationdate { get; private set; }

        public BoletoPayment(double amount, int id) : base(amount, id) 
        {
            Expirationdate = DateTime.Now.AddDays(3);
            BarCode = GenerateFakeBarCode();
        }

        public override string PaymentMethodName => "Boleto Bancário";

        public override bool Process(double amount)
        {
            if(amount > 0)
            {
                Console.WriteLine($"Boleto gerado com sucesso: {BarCode}");
                Status = PaymentStatus.Pending;
                return true;
            }
            return false;
        }
        private string GenerateFakeBarCode()
        {
            return Guid.NewGuid().ToString().Replace("-", "").Substring(0,20);
        }
    }
}
