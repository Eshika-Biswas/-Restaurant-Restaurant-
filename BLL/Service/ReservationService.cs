using DAL.Model;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{

    
        public class ReservationService
        {
        public static List<Reservation> Get()
        {
            return ReservationRepo.Get();
        }

        public static Reservation Get(int id)
        {
            return ReservationRepo.Get(id);
        }

        public static bool Create(Reservation reserve)
        {
            return ReservationRepo.Create(reserve);
        }

        public static bool Update(Reservation reserve)
        {
            return ReservationRepo.Update(reserve);
        }

        public static bool Delete(int id)
        {
            return ReservationRepo.Delete(id);
        }
    }
}



