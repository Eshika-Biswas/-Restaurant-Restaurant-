using DAL.Model;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Service
{
    public class UserService
    {
        public static List<User> Get() => UserRepo.Get();

        public static User Get(int id) => UserRepo.Get(id);

        public static bool Create(User user) => UserRepo.Create(user);

        public static bool Update(User user) => UserRepo.Update(user);

        public static bool Delete(int id) => UserRepo.Delete(id);
    }
}
