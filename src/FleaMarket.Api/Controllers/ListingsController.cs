using System.Security.Claims;
using FleaMarket.Api.Models;
using FleaMarket.Core.Entities;
using FleaMarket.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FleaMarket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly IListingRepository _listingRepository;
    private readonly IFavoriteRepository _favoriteRepository;

    public ListingsController(IListingRepository listingRepository, IFavoriteRepository favoriteRepository)
    {
        _listingRepository = listingRepository;
        _favoriteRepository = favoriteRepository;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<ListingResponse>>> GetAll(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        var listings = await _listingRepository.GetAllAsync(page, pageSize);
        var totalCount = await _listingRepository.GetTotalCountAsync();
        return Ok(new PagedResponse<ListingResponse>(
            listings.Select(MapToResponse).ToList(), totalCount, page, pageSize));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ListingResponse>> GetById(Guid id)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return NotFound();
        return Ok(MapToResponse(listing));
    }

    [HttpGet("search")]
    public async Task<ActionResult<PagedResponse<ListingResponse>>> Search(
        [FromQuery] string? q, [FromQuery] int? categoryId,
        [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        var listings = await _listingRepository.SearchAsync(q ?? "", categoryId, minPrice, maxPrice, page, pageSize);
        var totalCount = await _listingRepository.GetTotalCountAsync(q, categoryId);
        return Ok(new PagedResponse<ListingResponse>(
            listings.Select(MapToResponse).ToList(), totalCount, page, pageSize));
    }

    [HttpGet("seller/{sellerId:guid}")]
    public async Task<ActionResult<PagedResponse<ListingResponse>>> GetBySeller(
        Guid sellerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        var listings = await _listingRepository.GetBySellerAsync(sellerId, page, pageSize);
        return Ok(new PagedResponse<ListingResponse>(
            listings.Select(MapToResponse).ToList(), 0, page, pageSize));
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<ListingResponse>> Create(CreateListingRequest request)
    {
        var userId = GetUserId();
        var listing = new Listing
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Price = request.Price,
            Currency = request.Currency ?? "RUB",
            CategoryId = request.CategoryId,
            Location = request.Location,
            SellerId = userId,
            Images = request.ImageUrls?.Select((url, i) => new ListingImage
            {
                Id = Guid.NewGuid(),
                Url = url,
                SortOrder = i
            }).ToList() ?? new List<ListingImage>()
        };

        await _listingRepository.AddAsync(listing);
        var created = await _listingRepository.GetByIdAsync(listing.Id);
        return CreatedAtAction(nameof(GetById), new { id = listing.Id }, MapToResponse(created!));
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateListingRequest request)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return NotFound();
        if (listing.SellerId != GetUserId()) return Forbid();

        if (request.Title != null) listing.Title = request.Title;
        if (request.Description != null) listing.Description = request.Description;
        if (request.Price.HasValue) listing.Price = request.Price.Value;
        if (request.CategoryId.HasValue) listing.CategoryId = request.CategoryId.Value;
        if (request.Location != null) listing.Location = request.Location;
        if (request.Status != null && Enum.TryParse<ListingStatus>(request.Status, true, out var status))
            listing.Status = status;

        await _listingRepository.UpdateAsync(listing);
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return NotFound();
        if (listing.SellerId != GetUserId()) return Forbid();

        await _listingRepository.DeleteAsync(id);
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:guid}/favorite")]
    public async Task<IActionResult> AddFavorite(Guid id)
    {
        var listing = await _listingRepository.GetByIdAsync(id);
        if (listing == null) return NotFound();

        var userId = GetUserId();
        if (await _favoriteRepository.ExistsAsync(userId, id))
            return Conflict(new { message = "Объявление уже в избранном." });

        await _favoriteRepository.AddAsync(userId, id);
        return Ok();
    }

    [Authorize]
    [HttpDelete("{id:guid}/favorite")]
    public async Task<IActionResult> RemoveFavorite(Guid id)
    {
        var userId = GetUserId();
        if (!await _favoriteRepository.ExistsAsync(userId, id))
            return NotFound();

        await _favoriteRepository.RemoveAsync(userId, id);
        return NoContent();
    }

    private Guid GetUserId() =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private static ListingResponse MapToResponse(Listing l) => new(
        l.Id, l.Title, l.Description, l.Price, l.Currency,
        l.Status.ToString(), l.Location, l.CreatedAt, l.UpdatedAt,
        new SellerInfo(l.Seller.Id, l.Seller.UserName, l.Seller.AvatarUrl),
        new CategoryInfo(l.Category.Id, l.Category.Name),
        l.Images.OrderBy(i => i.SortOrder).Select(i => i.Url).ToList());
}
