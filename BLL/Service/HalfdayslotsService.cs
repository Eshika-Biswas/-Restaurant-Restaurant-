using DAL.Model;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class HalfdayslotsService
    {
        public static List<Halfdayslots> Get()
        {
            return HalfdayslotsRepo.Get();
        }

        public static Halfdayslots Get(int id)
        {
            return HalfdayslotsRepo.Get(id);
        }

        public static bool Create(Halfdayslots slot)
        {
            return HalfdayslotsRepo.Create(slot);
        }

        public static bool Update(Halfdayslots slot)
        {
            return HalfdayslotsRepo.Update(slot);
        }

        public static bool Delete(int id)
        {
            return HalfdayslotsRepo.Delete(id);
        }
    }
}
