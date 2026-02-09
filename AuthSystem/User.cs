using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthSystem
{
    public class User
    {
        public string Email { get; }
        public string Name { get; }

        public User(string email, string name)
        {
            Email = email;
            Name = name;
        }
    }
}
