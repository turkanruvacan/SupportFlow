using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Enums;
using HelpDesk_ai.Models;
using HelpDesk_ai.Services;

namespace HelpDesk_ai.Data
{
    public static class SeedData
    {
        public static void Initialize(
            UserService userService,
            CategoryService categoryService)
        {
            userService.CreateUser(new User
            {
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@helpdesk.com",
                PasswordHash = "DEMO_ONLY",
                Role = UserRole.Admin
            });

            userService.CreateUser(new User
            {
                FirstName = "Ahmet",
                LastName = "Yilmaz",
                Email = "ahmet@helpdesk.com",
                PasswordHash = "DEMO_ONLY",
                Role = UserRole.SupportAgent
            });

            userService.CreateUser(new User
            {
                FirstName = "Ayse",
                LastName = "Demir",
                Email = "ayse@helpdesk.com",
                PasswordHash = "DEMO_ONLY",
                Role = UserRole.Employee
            });

            categoryService.CreateCategory(new Category
            {
                Name = "Hardware",
                Description = "Hardware problems"
            });

            categoryService.CreateCategory(new Category
            {
                Name = "Software",
                Description = "Software problems"
            });

            categoryService.CreateCategory(new Category
            {
                Name = "Network",
                Description = "Network and internet problems"
            });

            categoryService.CreateCategory(new Category
            {
                Name = "Access",
                Description = "Account and access problems"
            });
        }
    }
}
