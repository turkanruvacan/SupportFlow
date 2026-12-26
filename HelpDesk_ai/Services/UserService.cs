using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Data;
using HelpDesk_ai.Interfaces;
using HelpDesk_ai.Models;

namespace HelpDesk_ai.Services
{
    public class UserService : IUserService
    {
        private readonly InMemoryDataStore _store;

        public UserService(InMemoryDataStore store)
        {
            _store = store;
        }

        public void CreateUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (string.IsNullOrWhiteSpace(user.FirstName))
                throw new ArgumentException("First name is required.");

            if (string.IsNullOrWhiteSpace(user.LastName))
                throw new ArgumentException("Last name is required.");

            if (string.IsNullOrWhiteSpace(user.Email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(user.PasswordHash))
                throw new ArgumentException("Password hash is required.");

            if (_store.Users.Any(u =>
                u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Email already exists.");
            }

            user.Id = _store.Users.Count == 0
                ? 1
                : _store.Users.Max(u => u.Id) + 1;

            _store.Users.Add(user);
        }

        public User? GetUserById(int id)
        {
            return _store.Users.FirstOrDefault(u => u.Id == id);
        }

        public List<User> GetAllUsers()
        {
            return _store.Users.ToList();
        }

        public void UpdateUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var existingUser = GetUserById(user.Id)
                ?? throw new InvalidOperationException("User not found.");

            if (string.IsNullOrWhiteSpace(user.FirstName) ||
                string.IsNullOrWhiteSpace(user.LastName))
            {
                throw new ArgumentException("Name fields cannot be empty.");
            }

            if (_store.Users.Any(u =>
                u.Id != user.Id &&
                u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Email already exists.");
            }

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.Role = user.Role;
            existingUser.MarkAsUpdated();
        }

        public void DeactivateUser(int id)
        {
            var user = GetUserById(id)
                ?? throw new InvalidOperationException("User not found.");

            user.IsActive = false;
            user.MarkAsUpdated();
        }

        public User? GetUserByEmail(string email)
        {
            return _store.Users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }
    }
}
