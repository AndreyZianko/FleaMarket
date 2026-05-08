using FleaMarket.Core.Entities;

namespace FleaMarket.Core.Interfaces;

public interface IListingRepository
{
    Task<Listing?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<Listing>> GetAllAsync(int page, int pageSize);
    Task<IReadOnlyList<Listing>> SearchAsync(string query, int? categoryId, decimal? minPrice, decimal? maxPrice, int page, int pageSize);
    Task<IReadOnlyList<Listing>> GetBySellerAsync(Guid sellerId, int page, int pageSize);
    Task<int> GetTotalCountAsync(string? query = null, int? categoryId = null);
    Task<Listing> AddAsync(Listing listing);
    Task UpdateAsync(Listing listing);
    Task DeleteAsync(Guid id);
}
