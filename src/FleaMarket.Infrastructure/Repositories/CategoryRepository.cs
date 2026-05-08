using FleaMarket.Core.Entities;
using FleaMarket.Core.Interfaces;
using FleaMarket.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FleaMarket.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly FleaMarketDbContext _db;

    public CategoryRepository(FleaMarketDbContext db) => _db = db;

    public async Task<Category?> GetByIdAsync(int id) =>
        await _db.Categories
            .Include(c => c.SubCategories)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IReadOnlyList<Category>> GetAllAsync() =>
        await _db.Categories.OrderBy(c => c.Name).ToListAsync();

    public async Task<IReadOnlyList<Category>> GetRootCategoriesAsync() =>
        await _db.Categories
            .Where(c => c.ParentCategoryId == null)
            .Include(c => c.SubCategories)
            .OrderBy(c => c.Name)
            .ToListAsync();

    public async Task<Category> AddAsync(Category category)
    {
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task UpdateAsync(Category category)
    {
        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category != null)
        {
            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
        }
    }
}
