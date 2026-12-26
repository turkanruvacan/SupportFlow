using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Models;

namespace HelpDesk_ai.Interfaces
{
    public interface ICategoryService
    {
        void CreateCategory(Category category);

        Category? GetCategoryById(int id);

        List<Category> GetAllCategories();

        void UpdateCategory(Category category);

        void DeleteCategory(int id);
    }
}
