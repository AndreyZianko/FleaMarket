namespace FleaMarket.Core.Interfaces;

public interface IFavoriteRepository
{
    Task<bool> ExistsAsync(Guid userId, Guid listingId);
    Task AddAsync(Guid userId, Guid listingId);
    Task RemoveAsync(Guid userId, Guid listingId);
    Task<IReadOnlyList<Guid>> GetFavoriteListingIdsAsync(Guid userId);
}
