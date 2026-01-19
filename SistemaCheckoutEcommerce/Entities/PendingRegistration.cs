namespace SistemaCheckoutEcommerce.Entities
{
    public class PendingRegistration : Payment
    {
        public override string PaymentMethodName => "Aguardando definição";
        public PendingRegistration(double amount) : base(amount) { }
        public override bool Process(double amount) => false;
    }
}
