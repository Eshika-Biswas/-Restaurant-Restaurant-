using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
 public class DecorationsRepo
    {
        static UserContext usersContext;

        static DecorationsRepo()
        {
            usersContext = new UserContext();
        }

        public static List<Decorations> Get()
        {
            return usersContext.Decoration.ToList();
        }
        public static Decorations Get(int id)
        {
            return usersContext.Decoration.Find(id);
        }
        public static bool Create(Decorations decoration)
        {
            usersContext.Decoration.Add(decoration);
            return usersContext.SaveChanges() > 0;
        }
        public static bool Update(Decorations decoration)
        {
            var existing = usersContext.Decoration.Find(decoration.DecorationId);
            if (existing != null)
            {
                usersContext.Entry(existing).CurrentValues.SetValues(decoration);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }

        public static bool Delete(int id)
        {
            var decoration = usersContext.Decoration.Find(id);
            if (decoration != null)
            {
                usersContext.Decoration.Remove(decoration);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
    }
}
