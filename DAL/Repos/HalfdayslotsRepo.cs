using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class HalfdayslotsRepo
    {
        static UserContext usersContext;

        static HalfdayslotsRepo()
        {
            usersContext = new UserContext();
        }
        public static List<Halfdayslots> Get()
        {
            return usersContext.Halfdayslot.ToList();
        }
        public static Halfdayslots Get(int id)
        {
            return usersContext.Halfdayslot.Find(id);
        }
        public static bool Create(Halfdayslots slot)
        {
            usersContext.Halfdayslot.Add(slot);
            return usersContext.SaveChanges() > 0;
        }
        public static bool Update(Halfdayslots slot)
        {
            var existing = usersContext.Halfdayslot.Find(slot.SlotId);
            if (existing != null)
            {
                usersContext.Entry(existing).CurrentValues.SetValues(slot);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
        public static bool Delete(int id)
        {
            var slot = usersContext.Halfdayslot.Find(id);
            if (slot != null)
            {
                usersContext.Halfdayslot.Remove(slot);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
    }
}

