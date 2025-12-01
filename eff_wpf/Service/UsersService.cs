using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eff_wpf.Service
{
    public class UsersService
    {
        private readonly AppDbContext _db = BaseDbService.Instance.Context;
        public ObservableCollection<User> Users { get; set; } = new();

        public UsersService()
        {
            GetAll();
        }

        public void Add(User user)
        {
            var _user = new User
            {
                Login = user.Login,
                Name = user.Name,
                Email = user.Email,
                EmailPassword = user.EmailPassword,
                CreatedAt = user.CreatedAt,
                RoleId = user.RoleId,
                Profile = user.Profile
            };
            _db.Add(_user);
            Commit();
            Users.Add(_user);
        }

        public int Commit() => _db.SaveChanges();

        public void GetAll()
        {
            var users = _db.Users
               .Include(u => u.Profile)
               .Include(u => u.Role)
               .ToList();
            Users.Clear();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        public void Remove(User user)
        {
            _db.Remove(user);
            if (Commit() > 0 && Users.Contains(user))
                Users.Remove(user);
        }
        public bool IsLoginUnique(string login, int? currentUserId = null)
        {
            return !_db.Users.Any(u =>
                u.Login.ToLower() == login.ToLower() &&
                u.Id != (currentUserId ?? 0));
        }

        public bool IsEmailUnique(string email, int? currentUserId = null)
        {
            return !_db.Users.Any(u =>
                u.Email.ToLower() == email.ToLower() &&
                u.Id != (currentUserId ?? 0));
        }
    }
}
