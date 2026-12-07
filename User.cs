using System;
using System.Collections.Generic;
using System.Text;

namespace quiz
{
    internal class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public DateTime BirthDate { get; set; }
        public User()
        {

        }
        public User(string username, string password, DateTime birthDate)
        {
            Username = username;
            Password = password;
            BirthDate = birthDate;
        }
    }
}
