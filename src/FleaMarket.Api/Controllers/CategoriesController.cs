using FleaMarket.Api.Models;
using FleaMarket.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FleaMarket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoriesController(ICategoryRepository categoryRepository) =>
        _categoryRepository = categoryRepository;

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryInfo>>> GetAll()
    {
        var categories = await _categoryRepository.GetAllAsync();
        return Ok(categories.Select(c => new CategoryInfo(c.Id, c.Name)).ToList());
    }

    [HttpGet("tree")]
    public async Task<IActionResult> GetTree()
    {
        var categories = await _categoryRepository.GetRootCategoriesAsync();
        return Ok(categories.Select(c => new
        {
            c.Id,
            c.Name,
            SubCategories = c.SubCategories.Select(sc => new { sc.Id, sc.Name }).ToList()
        }));
    }
}
