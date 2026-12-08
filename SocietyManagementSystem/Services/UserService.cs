using System.Collections.Generic;
namespace SocietyManagementSystem
{
    class UserService
    {
        private UserRepository repository;
        private List<User> users;
        public UserService() { repository = new UserRepository(); users = repository.LoadUsers(); }
        public bool SignUp(string username, string password)
        {
            foreach (User u in users) if (u.username.Equals(username, System.StringComparison.OrdinalIgnoreCase)) return false;
            users.Add(new User(username, password)); repository.SaveUsers(users); return true;
        }
        public bool Login(string username, string password)
        { foreach (User u in users) if (u.username == username && u.password == password) return true; return false; }
    }
}
