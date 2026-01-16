using System;
using System.Globalization;
using SistemaCheckoutEcommerce.Entities;
using SistemaCheckoutEcommerce.Services;

namespace SistemaCheckoutEcommerce
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PaymentService paymentService = new PaymentService();

            Console.WriteLine("SISTEMA DE E-COMMERCE");
            Console.Write("\nFormas de pagamento:");
            Console.Write("\n1. Cartão de crédito");
            Console.Write("\n2. Boleto");
            Console.Write("\n\nEscolha sua forma de pagamento: ");
            char resp = char.Parse(Console.ReadLine());

            switch (resp)
            {
                case '1':
                    Console.Write("\nDigite o número do cartão: ");
                    string numberCard = Console.ReadLine();
                    Console.Write("Para verificarmos seu limite, digite seu salário: ");
                    double salary = double.Parse(Console.ReadLine());

                    CreditCardPayment creditPay = new CreditCardPayment(numberCard, salary, 5000);
                    paymentService.AddPayment(creditPay);
                    break;
                case '2':
                    BoletoPayment boletoPay = new BoletoPayment(5000);
                    paymentService.AddPayment(boletoPay);
                    break;
            }

            paymentService.ProcessAll(p =>
            {
                Console.WriteLine($"[NOTIFICAÇÃO] Nota Fiscal gerada. ");
                Console.WriteLine($"[NOTIFICAÇÃO] Valor: {p.Amount.ToString("F2", CultureInfo.InvariantCulture)}");
            });
            Console.ReadKey();
        }
    }
}
