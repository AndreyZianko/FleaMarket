using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FleaMarket.API.Data;
using FleaMarket.API.DTOs;

namespace FleaMarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
    {
        var categories = await _context.Categories
            .Include(c => c.Listings)
            .Select(c => new CategoryDto(
                c.Id,
                c.Name,
                c.Description,
                c.Listings.Count
            ))
            .ToListAsync();

        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Listings)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
            return NotFound();

        return Ok(new CategoryDto(
            category.Id,
            category.Name,
            category.Description,
            category.Listings.Count
        ));
    }
}
