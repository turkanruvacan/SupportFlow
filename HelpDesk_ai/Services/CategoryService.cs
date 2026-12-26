using System;
using System.Collections.Generic;
using System.Text;
using HelpDesk_ai.Data;
using HelpDesk_ai.Interfaces;
using HelpDesk_ai.Models;

namespace HelpDesk_ai.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly InMemoryDataStore _store;

        public CategoryService(InMemoryDataStore store)
        {
            _store = store;
        }

        public void CreateCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Category name is required.");

            if (_store.Categories.Any(c =>
                c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Category already exists.");
            }

            category.Id = _store.Categories.Count == 0
                ? 1
                : _store.Categories.Max(c => c.Id) + 1;

            _store.Categories.Add(category);
        }

        public Category? GetCategoryById(int id)
        {
            return _store.Categories.FirstOrDefault(c => c.Id == id);
        }

        public List<Category> GetAllCategories()
        {
            return _store.Categories
                .Where(c => c.IsActive)
                .ToList();
        }

        public void UpdateCategory(Category category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            var existing = GetCategoryById(category.Id)
                ?? throw new InvalidOperationException("Category not found.");

            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Category name is required.");

            if (_store.Categories.Any(c =>
                c.Id != category.Id &&
                c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new InvalidOperationException("Category name already exists.");
            }

            existing.Name = category.Name;
            existing.Description = category.Description;
            existing.MarkAsUpdated();
        }

        public void DeleteCategory(int id)
        {
            var category = GetCategoryById(id)
                ?? throw new InvalidOperationException("Category not found.");

            category.IsActive = false;
            category.MarkAsUpdated();
        }
    }
}
