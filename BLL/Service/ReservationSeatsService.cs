using DAL.Model;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class ReservationSeatsService
    {
        public static List<ReservationSeats> Get()
        {
            return ReservationSeatsRepo.Get();
        }

        public static ReservationSeats Get(int id)
        {
            return ReservationSeatsRepo.Get(id);
        }

        public static bool Create(ReservationSeats seat)
        {
            return ReservationSeatsRepo.Create(seat);
        }

        public static bool Update(ReservationSeats seat)
        {
            return ReservationSeatsRepo.Update(seat);
        }

        public static bool Delete(int id)
        {
            return ReservationSeatsRepo.Delete(id);
        }
    }
}

