using DAL.Model;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class PaymentService
    {
        public static List<Payment> Get()
        {
            return PaymentRepo.Get();
        }

        // Get single payment by ID
        public static Payment Get(int id)
        {
            return PaymentRepo.Get(id);
        }

        // Create new payment
        public static bool Create(Payment payment)
        {
            return PaymentRepo.Create(payment);
        }

        // Update existing payment
        public static bool Update(Payment payment)
        {
            return PaymentRepo.Update(payment);
        }

        // Delete payment by ID
        public static bool Delete(int id)
        {
            return PaymentRepo.Delete(id);
        }
    }
}
