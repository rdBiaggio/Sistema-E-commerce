namespace SistemaCheckoutEcommerce.Services
{
    public interface IPaymentProcessor
    {
        bool Process(double amount);
        string PaymentMethodName { get; }
    }
}
