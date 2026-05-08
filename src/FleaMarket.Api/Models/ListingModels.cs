namespace FleaMarket.Api.Models;

public record CreateListingRequest(
    string Title,
    string Description,
    decimal Price,
    string? Currency,
    int CategoryId,
    string? Location,
    List<string>? ImageUrls);

public record UpdateListingRequest(
    string? Title,
    string? Description,
    decimal? Price,
    int? CategoryId,
    string? Location,
    string? Status);

public record ListingResponse(
    Guid Id,
    string Title,
    string Description,
    decimal Price,
    string Currency,
    string Status,
    string? Location,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    SellerInfo Seller,
    CategoryInfo Category,
    List<string> ImageUrls);

public record SellerInfo(Guid Id, string UserName, string? AvatarUrl);
public record CategoryInfo(int Id, string Name);

public record PagedResponse<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);
