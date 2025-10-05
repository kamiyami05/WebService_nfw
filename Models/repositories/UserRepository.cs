using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using WebRestful_nfw.Models.entities;
using WebRestful_nfw.Models.modelviews;

namespace WebRestful_nfw.Models.repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly outerity_shopEntities _context = new outerity_shopEntities();

        public IEnumerable<UserView> GetAll()
        {
            return _context.users
                .OrderByDescending(u => u.created_at)
                .ToList()
                .Select(u => new UserView
                {
                    Id = u.id,
                    Username = u.name,
                    Email = u.email,
                    Role = u.role,
                    Status = u.status,
                    CreatedAt = u.created_at.Value
                }).ToList();
        }

        public UserView GetById(int id)
        {
            var user = _context.users.Find(id);
            if (user == null) return null;

            return new UserView
            {
                Id = user.id,
                Username = user.name,
                Email = user.email,
                Role = user.role
            };
        }

        public void Add(UserView model)
        {
            if (_context.users.Any(u => u.email == model.Email))
            {
                throw new Exception("Email đã tồn tại.");
            }
            var passwordHasher = new PasswordHasher();
            var newUser = new user
            {
                name = model.Username,
                email = model.Email,
                password = passwordHasher.HashPassword(model.Password),
                role = model.Role,
                created_at = DateTime.Now
            };
            _context.users.Add(newUser);
            _context.SaveChanges();
        }

        public void Update(UserView model)
        {
            var userInDb = _context.users.Find(model.Id);
            if (userInDb != null)
            {
                if (_context.users.Any(u => u.email == model.Email && u.id != model.Id))
                {
                    throw new Exception("Email đã tồn tại.");
                }
                userInDb.name = model.Username;
                userInDb.email = model.Email;
                userInDb.role = model.Role;
                _context.SaveChanges();
            }
        }

        public void Lock(int id)
        {
            var user = _context.users.Find(id);
            if (user != null)
            {
                user.status = user.status == "Active" ? "Locked" : "Active";
                _context.SaveChanges();
            }
        }
    }
}