using System;

namespace SistemaCheckoutEcommerce.Entities.Exceptions
{
    public class DomainException : ApplicationException
    {
        public DomainException(string message) : base(message)
        {
        }
    }
    public class InsufficientFundsException : DomainException
    {
        public InsufficientFundsException(string message) : base(message) 
        { 
        }
    }
}
