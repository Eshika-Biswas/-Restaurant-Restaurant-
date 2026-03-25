using DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repos
{
    public class UserRepo
    {
        static UserContext usersContext;

        static UserRepo()
        {
            usersContext = new UserContext();
        }

        public static List<User> Get() => usersContext.users.ToList();

        public static User Get(int id) => usersContext.users.Find(id);

        public static bool Create(User user)
        {
            usersContext.users.Add(user);
            return usersContext.SaveChanges() > 0;
        }

        public static bool Update(User user)
        {
            var exUser = usersContext.users.Find(user.UserId);
            if (exUser != null)
            {
                usersContext.Entry(exUser).CurrentValues.SetValues(user);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }

        public static bool Delete(int id)
        {
            var exUser = usersContext.users.Find(id);
            if (exUser != null)
            {
                usersContext.users.Remove(exUser);
                return usersContext.SaveChanges() > 0;
            }
            return false;
        }
    }
}

