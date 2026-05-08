using FleaMarket.Core.Entities;
using FleaMarket.Core.Interfaces;
using FleaMarket.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FleaMarket.Infrastructure.Repositories;

public class ListingRepository : IListingRepository
{
    private readonly FleaMarketDbContext _db;

    public ListingRepository(FleaMarketDbContext db) => _db = db;

    public async Task<Listing?> GetByIdAsync(Guid id) =>
        await _db.Listings
            .Include(l => l.Seller)
            .Include(l => l.Category)
            .Include(l => l.Images.OrderBy(i => i.SortOrder))
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<IReadOnlyList<Listing>> GetAllAsync(int page, int pageSize) =>
        await _db.Listings
            .Include(l => l.Seller)
            .Include(l => l.Category)
            .Include(l => l.Images.OrderBy(i => i.SortOrder))
            .Where(l => l.Status == ListingStatus.Active)
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<IReadOnlyList<Listing>> SearchAsync(string query, int? categoryId, decimal? minPrice, decimal? maxPrice, int page, int pageSize)
    {
        var q = _db.Listings
            .Include(l => l.Seller)
            .Include(l => l.Category)
            .Include(l => l.Images.OrderBy(i => i.SortOrder))
            .Where(l => l.Status == ListingStatus.Active)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(l => l.Title.Contains(query) || l.Description.Contains(query));

        if (categoryId.HasValue)
            q = q.Where(l => l.CategoryId == categoryId.Value);

        if (minPrice.HasValue)
            q = q.Where(l => l.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            q = q.Where(l => l.Price <= maxPrice.Value);

        return await q
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Listing>> GetBySellerAsync(Guid sellerId, int page, int pageSize) =>
        await _db.Listings
            .Include(l => l.Category)
            .Include(l => l.Images.OrderBy(i => i.SortOrder))
            .Where(l => l.SellerId == sellerId)
            .OrderByDescending(l => l.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

    public async Task<int> GetTotalCountAsync(string? query = null, int? categoryId = null)
    {
        var q = _db.Listings.Where(l => l.Status == ListingStatus.Active).AsQueryable();
        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(l => l.Title.Contains(query) || l.Description.Contains(query));
        if (categoryId.HasValue)
            q = q.Where(l => l.CategoryId == categoryId.Value);
        return await q.CountAsync();
    }

    public async Task<Listing> AddAsync(Listing listing)
    {
        _db.Listings.Add(listing);
        await _db.SaveChangesAsync();
        return listing;
    }

    public async Task UpdateAsync(Listing listing)
    {
        listing.UpdatedAt = DateTime.UtcNow;
        _db.Listings.Update(listing);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var listing = await _db.Listings.FindAsync(id);
        if (listing != null)
        {
            _db.Listings.Remove(listing);
            await _db.SaveChangesAsync();
        }
    }
}
