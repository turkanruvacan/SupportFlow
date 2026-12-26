using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Models;

namespace HelpDesk_ai.Interfaces
{
    public interface IUserService
    {
        void CreateUser(User user);

        User? GetUserById(int id);

        List<User> GetAllUsers();

        void UpdateUser(User user);

        void DeactivateUser(int id);

        User? GetUserByEmail(string email);
    }
}
