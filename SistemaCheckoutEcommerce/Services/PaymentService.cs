using System;
using System.Collections.Generic;
using System.Linq;
using SistemaCheckoutEcommerce.Entities;
using SistemaCheckoutEcommerce.Entities.Enums;

namespace SistemaCheckoutEcommerce.Services
{
    public class PaymentService
    {
        private List<Payment> _allpayment = new List<Payment>();

        public void AddPayment(Payment p) => _allpayment.Add(p);

        public Payment FindPending(int id)
        {
            return _allpayment.FirstOrDefault(p => p.Id == id && p.Status == PaymentStatus.Pending);
        }

        public List<Payment> GetAll() => _allpayment;

        public void ProcessAll(Action<Payment> callback)
        {
            foreach(var p in _allpayment.Where(p=> p.Status == PaymentStatus.Authorized))
            {
                callback(p);
            }
        }
        public void ReplacePayment(Payment oldPayment, Payment newPayment)
        {
            int index = _allpayment.IndexOf(oldPayment);
            if (index != -1)
            {
                _allpayment[index] = newPayment;
            }
        }
    }
}
