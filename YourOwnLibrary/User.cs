using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YourOwnLibrary
{
    public class User
    {
        public string? Username { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
        public string? Email { get; set; }
        public int Age { get; set; }
        public string? Gender { get; set; }

        public string pathtobooks { get; set; }

        public string pathtobookhistory { get; set; }

        public User() { }

        public User(string username, string password, string email, int age, string gender)
        {
            Username = username;
            PasswordHash = password;
            Email = email;
            Age = age;
            Gender = gender;
            pathtobooks = $"{username}_books.json";
            pathtobookhistory = $"{username}_history.json";
        }

        public override string ToString()
        {
            return $"{Username},{PasswordHash},{Email}";
        }
    }
}
    