using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FleaMarket.API.Data;
using FleaMarket.API.DTOs;
using FleaMarket.API.Models;

namespace FleaMarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ListingsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ListingsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ListingDto>>> GetAll(
        [FromQuery] int? categoryId,
        [FromQuery] string? search,
        [FromQuery] string? status)
    {
        var query = _context.Listings.Include(l => l.Category).AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(l => l.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(l =>
                l.Title.Contains(search) ||
                l.Description.Contains(search));

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<ListingStatus>(status, true, out var parsedStatus))
            query = query.Where(l => l.Status == parsedStatus);

        var listings = await query
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => MapToDto(l))
            .ToListAsync();

        return Ok(listings);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ListingDto>> GetById(int id)
    {
        var listing = await _context.Listings
            .Include(l => l.Category)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (listing is null)
            return NotFound();

        return Ok(MapToDto(listing));
    }

    [HttpPost]
    public async Task<ActionResult<ListingDto>> Create([FromBody] CreateListingDto dto)
    {
        var category = await _context.Categories.FindAsync(dto.CategoryId);
        if (category is null)
            return BadRequest("Invalid category.");

        var listing = new Listing
        {
            Title = dto.Title,
            Description = dto.Description,
            Price = dto.Price,
            ImageUrl = dto.ImageUrl,
            SellerName = dto.SellerName,
            SellerEmail = dto.SellerEmail,
            CategoryId = dto.CategoryId,
            Category = category,
            CreatedAt = DateTime.UtcNow,
            Status = ListingStatus.Active
        };

        _context.Listings.Add(listing);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = listing.Id }, MapToDto(listing));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ListingDto>> Update(int id, [FromBody] UpdateListingDto dto)
    {
        var listing = await _context.Listings
            .Include(l => l.Category)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (listing is null)
            return NotFound();

        listing.Title = dto.Title;
        listing.Description = dto.Description;
        listing.Price = dto.Price;
        listing.ImageUrl = dto.ImageUrl;
        listing.UpdatedAt = DateTime.UtcNow;

        if (Enum.TryParse<ListingStatus>(dto.Status, true, out var status))
            listing.Status = status;

        await _context.SaveChangesAsync();

        return Ok(MapToDto(listing));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var listing = await _context.Listings.FindAsync(id);
        if (listing is null)
            return NotFound();

        _context.Listings.Remove(listing);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ListingDto MapToDto(Listing l) => new(
        l.Id,
        l.Title,
        l.Description,
        l.Price,
        l.ImageUrl,
        l.SellerName,
        l.SellerEmail,
        l.Status.ToString(),
        l.CreatedAt,
        l.CategoryId,
        l.Category.Name
    );
}
