using DAL.Model;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class ReservationDecorationsServicecs
    {
        public static List<ReservationDecorations> Get()
        {
            return ReservationDecorationsRepo.Get();
        }

        public static ReservationDecorations Get(int id)
        {
            return ReservationDecorationsRepo.Get(id);
        }

        public static bool Create(ReservationDecorations reservationDecoration)
        {
            return ReservationDecorationsRepo.Create(reservationDecoration);
        }

        public static bool Update(ReservationDecorations reservationDecoration)
        {
            return ReservationDecorationsRepo.Update(reservationDecoration);
        }

        public static bool Delete(int id)
        {
            return ReservationDecorationsRepo.Delete(id);
        }

        public static bool Update(ReservationDecorationsServicecs reservationDecoration)
        {
            throw new NotImplementedException();
        }

        public static bool Create(ReservationDecorationsServicecs reservationDecoration)
        {
            throw new NotImplementedException();
        }
    }
}
