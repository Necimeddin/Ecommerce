using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using Yeni_Porto_Demo.Models;

namespace Yeni_Porto_Demo.Services
{
    public class CategoryService
    {
        private readonly MyDbContext _db;

        public CategoryService(MyDbContext db)
        {
            _db = db;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _db.Categories.ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            return await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Category> CreateAsync(Category category)
        {
            await _db.Categories.AddAsync(category);
            await _db.SaveChangesAsync();
            return category;
        }

        public async Task<Category> UpdateAsync(int id, Category category)
        {
            var exist = await _db.Categories.FindAsync(id);
            if (exist == null) return null;
            exist.Name = category.Name;
            await _db.SaveChangesAsync();
            return exist;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _db.Categories.FindAsync(id);
            if (existing == null) return false;
            _db.Categories.Remove(existing);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}