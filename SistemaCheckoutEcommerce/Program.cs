using SistemaCheckoutEcommerce.Entities;
using SistemaCheckoutEcommerce.Entities.Enums;
using SistemaCheckoutEcommerce.Entities.Exceptions;
using SistemaCheckoutEcommerce.Services;
using System;
using System.Globalization;

namespace SistemaCheckoutEcommerce
{
    internal class Program
    {
        static PaymentService _paymentService = new PaymentService();

        static void Main(string[] args)
        {
            bool continuar = true;
            while (continuar)
            {
                Console.WriteLine("=== BANCO AXUS - SISTEMA DE CHECKOUT ===");
                Console.WriteLine(" 1. Registrar novo valor (Gerar ID)");
                Console.WriteLine(" 2. Efetuar pagamento por ID");
                Console.WriteLine(" 3. Histórico completo");
                Console.WriteLine(" 0. Sair");
                Console.Write("\nEscolha uma opção: ");

                if (!char.TryParse(Console.ReadLine(), out char option)) continue;

                switch (option)
                {
                    case '1':
                        RegistrarValor();
                        break;
                    case '2':
                        EfetuarPagamento();
                        break;
                    case '3':
                        MostrarHistorico();
                        break;
                    case '0':
                        Console.WriteLine("Encerrando sistema... Obrigado!");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

        static void RegistrarValor()
        {
            Console.Clear();
            Console.WriteLine("--- NOVO REGISTRO ---");
            Console.Write("Digite o valor do pagamento: ");

            if (double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double value))
            {
                try
                {
                    var p = new PendingRegistration(value);
                    _paymentService.AddPayment(p);
                    Console.WriteLine($"\nPagamento registrado!");
                    Console.WriteLine($"ID gerado: {p.Id} (Use este ID para pagar na opção 2)");
                }
                catch (DomainException ex)
                {
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }
            else
            {
                Console.WriteLine("Valor inválido! Use o formato 0.00");
            }
            AguardarTecla();
        }

        static void EfetuarPagamento()
        {
            Console.Clear();
            Console.WriteLine("--- EFETUAR PAGAMENTO ---");
            Console.Write("Digite o ID do pagamento: ");

            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var pendente = _paymentService.FindPending(id);

                if (pendente != null)
                {
                    Console.WriteLine($"\nValor: {pendente.Amount:C2}");
                    Console.WriteLine("Escolha o método: [1] Débito | [2] Crédito | [3] Boleto");
                    string form = Console.ReadLine();

                    Payment novoPagamento = null;
                    try
                    {
                        if (form == "1")
                        {
                            Console.Write("Número do cartão (4 dígitos): ");
                            string numberCard = Console.ReadLine();
                            Console.Write("Saldo atual: ");
                            double balance = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                            novoPagamento = new DebitCardPayment(numberCard, balance, pendente.Amount, pendente.Id);
                        }
                        else if (form == "2")
                        {
                            Console.Write("Número do cartão (4 dígitos): ");
                            string num = Console.ReadLine();
                            Console.Write("Salário: ");
                            double sal = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                            novoPagamento = new CreditCardPayment(num, sal, pendente.Amount, pendente.Id);
                        }
                        else if (form == "3")
                        {
                            novoPagamento = new BoletoPayment(pendente.Amount, pendente.Id);
                        }

                        if (novoPagamento != null)
                        {
                            _paymentService.ReplacePayment(pendente, novoPagamento);

                            if (novoPagamento.Process(novoPagamento.Amount))
                                Console.WriteLine("\nPAGAMENTO AUTORIZADO!");
                            else
                                Console.WriteLine("\nPAGAMENTO REJEITADO PELO BANCO.");
                        }
                    }
                    catch (DomainException ex) { Console.WriteLine($"\nErro: {ex.Message}"); }
                    catch (FormatException) { Console.WriteLine("\nErro: Dados em formato inválido."); }
                }
                else
                {
                    Console.WriteLine("\nID não encontrado ou já processado.");
                }
            }
            AguardarTecla();
        }

        static void MostrarHistorico()
        {
            Console.Clear();
            Console.WriteLine("--- HISTÓRICO DE TRANSAÇÕES ---");
            var lista = _paymentService.GetAll();

            if (lista.Count == 0) Console.WriteLine("Nenhum registro encontrado.");

            foreach (var p in lista)
            {
                if (p.Status == PaymentStatus.Authorized) Console.ForegroundColor = ConsoleColor.Green;
                else if (p.Status == PaymentStatus.Rejected) Console.ForegroundColor = ConsoleColor.Red;
                else Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine($"ID: {p.Id} | Método: {p.PaymentMethodName.PadRight(20)} | Valor: {p.Amount:C2} | Status: {p.Status}");
                Console.ResetColor();
            }
            AguardarTecla();
        }

        static void AguardarTecla()
        {
            Console.WriteLine("\nPressione qualquer tecla para voltar...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}