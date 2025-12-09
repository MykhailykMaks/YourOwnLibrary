using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace YourOwnLibrary
{
    public class UserManager
    {
        public Dictionary<string, User> Users { get; set; }
        private const string FilePath = "users.json";

        public UserManager()
        {
            Users = new Dictionary<string, User>();
            LoadUsersFromFileJson();
        }

        public void AddUser(User user)
        {
            if (!Users.ContainsKey(user.Username.ToLower()))
            {
                Users[user.Username.ToLower()] = user;
            }
        }

        public bool CheckCredentials(string username, string password)
        {
            if (Users.TryGetValue(username.ToLower(), out var user))
            {
                string enteredHash = HashPassword(password, user.Salt);
                return enteredHash == user.PasswordHash;
            }
            return false;
        }

        public void SaveUsersToFileJson()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(Users, options);
            File.WriteAllText(FilePath, json);
        }

        public void LoadUsersFromFileJson()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    var json = File.ReadAllText(FilePath);

                    if (string.IsNullOrWhiteSpace(json) || json == "{}" || json == "[]")
                    {
                        Users = new Dictionary<string, User>();
                        return;
                    }

                    Users = JsonSerializer.Deserialize<Dictionary<string, User>>(json)
                            ?? new Dictionary<string, User>();
                }
                catch
                {
                    Users = new Dictionary<string, User>();
                }
            }
        }

        public static string GenerateSalt(int length = 32)
        {
            byte[] saltBytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }

        public static string HashPassword(string password, string salt)
        {
            string saltedPassword = password + salt;
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
                return Convert.ToBase64String(bytes);
            }
        }
    }
}