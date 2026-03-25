using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class ReservationDecorationsRepo
    {
        static UserContext usersContext;

        static ReservationDecorationsRepo()
        {
            usersContext = new UserContext();
        }
        public static List<ReservationDecorations> Get()
        {
            return usersContext.ReservationDecoration.ToList();
        }
        public static ReservationDecorations Get(int id)
        {
            return usersContext.ReservationDecoration.Find(id);
        }
        public static bool Create(ReservationDecorations reservationDecoration)
        {
            usersContext.ReservationDecoration.Add(reservationDecoration);
            return usersContext.SaveChanges() > 0;
        }
        public static bool Update(ReservationDecorations reservationDecoration)
        {
            var existing = usersContext.ReservationDecoration.Find(reservationDecoration.Id);
            if (existing != null)
            {
                usersContext.Entry(existing).CurrentValues.SetValues(reservationDecoration);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
        public static bool Delete(int id)
        {
            var reservationDecoration = usersContext.ReservationDecoration.Find(id);
            if (reservationDecoration != null)
            {
                usersContext.ReservationDecoration.Remove(reservationDecoration);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
    }
}

