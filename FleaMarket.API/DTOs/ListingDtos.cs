using FleaMarket.API.Models;

namespace FleaMarket.API.DTOs;

public record ListingDto(
    int Id,
    string Title,
    string Description,
    decimal Price,
    string? ImageUrl,
    string SellerName,
    string SellerEmail,
    string Status,
    DateTime CreatedAt,
    int CategoryId,
    string CategoryName
);

public record CreateListingDto(
    string Title,
    string Description,
    decimal Price,
    string? ImageUrl,
    string SellerName,
    string SellerEmail,
    int CategoryId
);

public record UpdateListingDto(
    string Title,
    string Description,
    decimal Price,
    string? ImageUrl,
    string Status
);
