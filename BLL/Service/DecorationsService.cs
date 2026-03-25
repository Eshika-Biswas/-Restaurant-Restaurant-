using DAL.Model;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class DecorationsService
    {
        public static List<Decorations> Get()
        {
            return DecorationsRepo.Get();
        }

        public static Decorations Get(int id)
        {
            return DecorationsRepo.Get(id);
        }

        public static bool Create(Decorations decoration)
        {
            return DecorationsRepo.Create(decoration);
        }

        public static bool Update(Decorations decoration)
        {
            return DecorationsRepo.Update(decoration);
        }

        public static bool Delete(int id)
        {
            return DecorationsRepo.Delete(id);
        }
    }
}
