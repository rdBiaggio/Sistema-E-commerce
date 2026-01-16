using System;
using System.Collections.Generic;
using SistemaCheckoutEcommerce.Entities;
using SistemaCheckoutEcommerce.Entities.Enums;

namespace SistemaCheckoutEcommerce.Services
{
    public class PaymentService
    {
        private List<Payment> _payment = new List<Payment>();

        public void AddPayment(Payment payment)
        {
            _payment.Add(payment);
        }

        public void ProcessAll(Action<Payment> callback)
        {
            foreach(var p in _payment)
            {
                bool isOk = p.Process(p.Amount);
                try
                {
                    if (isOk && p.Status == PaymentStatus.Authorized)
                    {
                        callback(p);
                    }
                    else { throw new Exception("\nPagamento registrado. Aguardando compensação para gerar nota fiscal"); }
                }
                catch (Exception e) { Console.WriteLine("Erro inesperado: " + e.Message); }
            }
        }
    }
}
