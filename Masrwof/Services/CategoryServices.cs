using Masrwof.Interfaces;
using Masrwof.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Masrwof.Data;
using System.Linq;

namespace Masrwof.Services
{
    public class CategoryServices :  ICategoryServics
    {
        private readonly AppDbContext _context;

        public CategoryServices(AppDbContext context)
        {
            _context = context;
            _context.Database.EnsureCreated();
        }

        public void InitializeDatabase()
        {
            _context.Database.EnsureCreated();
        }

        public List<Category> GetAllCategories()
        {
            return _context.Categories.OrderBy(c => c.Name).ToList();
        }
        public Category GetCategoryById(Guid id)
        {
            return _context.Categories.FirstOrDefault(c => c.Id == id) ?? new Category();
        }
        public void UpdateCategory(Category category)
        {
            if (category == null) return;
            _context.Categories.Update(category);
            _context.SaveChanges();
        }
        public void AddCategory(Category category)
        {
            if (category == null) return;
            _context.Categories.Add(category);
            _context.SaveChanges();
        }
        public void DeleteCategory(Guid id)
        {
            var category = _context.Categories.FirstOrDefault(c => c.Id == id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }
        public decimal GetTotalCategories()
        {
            return _context.Categories.Count();
        }

    }
}
