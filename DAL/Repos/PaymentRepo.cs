using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
public class PaymentRepo
    {

        static UserContext usersContext;

        static PaymentRepo()
        {
            usersContext = new UserContext();
        }

        // 🔹 Get all payments
        public static List<Payment> Get()
        {
            return usersContext.Payments.ToList();
        }

        // 🔹 Get payment by ID
        public static Payment Get(int id)
        {
            return usersContext.Payments.Find(id);
        }

        // 🔹 Create new payment
        public static bool Create(Payment payment)
        {
            usersContext.Payments.Add(payment);
            return usersContext.SaveChanges() > 0;
        }

        // 🔹 Update payment
        public static bool Update(Payment payment)
        {
            var existing = usersContext.Payments.Find(payment.PaymentId);
            if (existing != null)
            {
                usersContext.Entry(existing).CurrentValues.SetValues(payment);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }

        // 🔹 Delete payment
        public static bool Delete(int id)
        {
            var payment = usersContext.Payments.Find(id);
            if (payment != null)
            {
                usersContext.Payments.Remove(payment);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
    }
}

