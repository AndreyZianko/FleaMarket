using FleaMarket.Core.Entities;
using FleaMarket.Core.Interfaces;
using FleaMarket.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FleaMarket.Infrastructure.Repositories;

public class FavoriteRepository : IFavoriteRepository
{
    private readonly FleaMarketDbContext _db;

    public FavoriteRepository(FleaMarketDbContext db) => _db = db;

    public Task<bool> ExistsAsync(Guid userId, Guid listingId) =>
        _db.Favorites.AnyAsync(f => f.UserId == userId && f.ListingId == listingId);

    public async Task AddAsync(Guid userId, Guid listingId)
    {
        _db.Favorites.Add(new Favorite { UserId = userId, ListingId = listingId });
        await _db.SaveChangesAsync();
    }

    public async Task RemoveAsync(Guid userId, Guid listingId)
    {
        var favorite = await _db.Favorites
            .FirstOrDefaultAsync(f => f.UserId == userId && f.ListingId == listingId);
        if (favorite != null)
        {
            _db.Favorites.Remove(favorite);
            await _db.SaveChangesAsync();
        }
    }

    public async Task<IReadOnlyList<Guid>> GetFavoriteListingIdsAsync(Guid userId) =>
        await _db.Favorites
            .Where(f => f.UserId == userId)
            .Select(f => f.ListingId)
            .ToListAsync();
}
