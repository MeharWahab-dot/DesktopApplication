using System.Collections.Generic;
using System.IO;
namespace SocietyManagementSystem
{
    class UserRepository
    {
        private string path = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "users.txt");
        public List<User> LoadUsers()
        {
            List<User> users = new List<User>();
            if (File.Exists(path))
                foreach (string line in File.ReadAllLines(path))
                {
                    string[] data = line.Split('|');
                    if (data.Length == 2) users.Add(new User(data[0], data[1]));
                }
            return users;
        }
        public void SaveUsers(List<User> users)
        {
            List<string> data = new List<string>();
            foreach (User u in users) data.Add(u.username + "|" + u.password);
            File.WriteAllLines(path, data);
        }
    }
}
