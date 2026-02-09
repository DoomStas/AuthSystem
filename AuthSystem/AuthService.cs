using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AuthSystem
{
    public class AuthService
    {
        private Dictionary<string, Dictionary<string, User>> users = new Dictionary<string, Dictionary<string, User>>();

        public bool Register(string email, string password, string name)
        {
            if (users.ContainsKey(email))
                return false;


            User user = new User(email, name);

            users[email] = new Dictionary<string, User>();
            users[email].Add(password, user);

            return true;
        }

        public User Login(string email, string password)
        {
            if (users.ContainsKey(email) && users[email].ContainsKey(password))
            {
                return users[email][password];
            }
            return null;
        }

        public bool ChangePassword(string email, string oldPassword, string newPassword)
        {
            if (users.ContainsKey(email) && users[email].ContainsKey(oldPassword))
            {
                User user = users[email][oldPassword];
                users[email].Remove(oldPassword);
                users[email].Add(newPassword, user);
                return true;
            }
            return false;
        }
    }
}
