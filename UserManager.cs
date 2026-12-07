using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace quiz
{
    internal class UserManager
    {
        private List<User> _users;
        private string _file = "users.json";

        public UserManager()
        {
            _users = new List<User>();
            if (File.Exists(_file))
            {
                _users = JsonSerializer.Deserialize<List<User>>(File.ReadAllText(_file)) ?? new List<User>();
            }
        }
        public void SaveUsers()
        {
            File.WriteAllText(_file, JsonSerializer.Serialize(_users));
        }

        public void Register()
        {
            Console.Write("\nUsername: ");
            string username = Console.ReadLine();
            if (_users.Any(u => u.Username == username))
            {
                Console.WriteLine("Username already taken");
                return;
            }
            Console.Write("Password: ");
            string password = Console.ReadLine();

            Console.Write("Date of Birth (dd.mm.yyyy): ");
            DateTime birthDate;
            try
            {
                birthDate = DateTime.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Invalid date");
                return;
            }

            _users.Add(new User(username, password, birthDate));

            SaveUsers();

            Console.WriteLine("Register successfull");
        }

        public User Login()
        {
            Console.Write("\nUsername: ");
            string username = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();
            User user = _users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user == null)
            {
                Console.WriteLine("Wrong username or password");
                return null;
            }
            Console.WriteLine("Log in successful");
            return user;
        }

        public void Settings(User user)
        {
            while (true)
            {
                Console.WriteLine("\n=== Settings ===");
                Console.WriteLine("1. Change password");
                Console.WriteLine("2. Change Birthday");
                Console.WriteLine("0. Back");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Enter new password: ");
                    user.Password = Console.ReadLine();
                    SaveUsers();
                    Console.WriteLine("Password changed");
                }
                else if (choice == "2")
                {
                    Console.Write("Enter new date of birth (dd.mm.yyyy): ");
                    DateTime date;
                    try
                    {
                        date = DateTime.Parse(Console.ReadLine());
                        user.BirthDate = date;
                        SaveUsers();
                        Console.WriteLine("Date of Birth changed");
                    }
                    catch
                    {
                        Console.WriteLine("Invalid date");
                    }
                }
                else if (choice == "0")
                {
                    break;
                }
            }
        }
    }
}
