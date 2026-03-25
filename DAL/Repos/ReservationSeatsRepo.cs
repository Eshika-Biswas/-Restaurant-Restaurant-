using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class ReservationSeatsRepo
    {
        static UserContext usersContext;

        static ReservationSeatsRepo()
        {
            usersContext = new UserContext();
        }
        public static List<ReservationSeats> Get()
        {
            return usersContext.ReservationSeat.ToList();
        }

        public static ReservationSeats Get(int id)
        {
            return usersContext.ReservationSeat.Find(id);
        }
        public static bool Create(ReservationSeats seat)
        {
            usersContext.ReservationSeat.Add(seat);
            return usersContext.SaveChanges() > 0;
        }
        public static bool Update(ReservationSeats seat)
        {
            var ex = usersContext.ReservationSeat.Find(seat.SeatId);
            if (ex != null)
            {
                usersContext.Entry(ex).CurrentValues.SetValues(seat);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
        public static bool Delete(int id)
        {
            var ex = usersContext.ReservationSeat.Find(id);
            if (ex != null)
            {
                usersContext.ReservationSeat.Remove(ex);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
    }
}


