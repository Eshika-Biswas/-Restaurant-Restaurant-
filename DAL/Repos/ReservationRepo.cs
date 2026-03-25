using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
   public class ReservationRepo
    {
        static UserContext usersContext;

        static ReservationRepo()
        {
            usersContext = new UserContext();
        }

        public static List<Reservation> Get()
        {
            return usersContext.Reservations.ToList();
        }

        public static Reservation Get(int id)
        {
            return usersContext.Reservations.Find(id);
        }


        public static bool Create(Reservation reserve)
        {
            usersContext.Reservations.Add(reserve);
            return usersContext.SaveChanges() > 0;
        }

        public static bool Update(Reservation reserve)
        {
            var ex = usersContext.Reservations.Find(reserve.ReservationId);
            if (ex != null)
            {
                usersContext.Entry(ex).CurrentValues.SetValues(reserve);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }



        public static bool Delete(int id)
        {
            var ex = usersContext.Reservations.Find(id);
            if (ex != null)
            {
                usersContext.Reservations.Remove(ex);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
    }
}

