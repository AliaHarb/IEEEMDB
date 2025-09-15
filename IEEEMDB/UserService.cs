using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IEEEMDB
{
    public class UserService
    {
        private List<User> users = new List<User>();
        private int nextId = 1;

        public User CreateUser(string name, string email)
        {
            var user = new User { Id = nextId++, Name = name, Email = email };
            users.Add(user);
            return user;
        }

        public User GetUser(int id) => users.FirstOrDefault(u => u.Id == id);
    }

}
