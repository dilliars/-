using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DanceStudioAPI.Data;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PromotionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PromotionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPromotions()
    {
        var promotions = await _context.Promotions
            .Where(p => p.IsActive && p.StartDate <= DateTime.UtcNow && p.EndDate >= DateTime.UtcNow)
            .OrderByDescending(p => p.StartDate)
            .ToListAsync();
        return Ok(promotions);
    }

    [HttpGet("all")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> GetAllPromotions()
    {
        var promotions = await _context.Promotions.ToListAsync();
        return Ok(promotions);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPromotion(int id)
    {
        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion == null)
            return NotFound();

        return Ok(promotion);
    }

    [HttpPost]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> CreatePromotion([FromBody] Promotion promotion)
    {
        _context.Promotions.Add(promotion);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetPromotion), new { id = promotion.Id }, promotion);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> UpdatePromotion(int id, [FromBody] Promotion promotion)
    {
        if (id != promotion.Id)
            return BadRequest();

        _context.Entry(promotion).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> DeletePromotion(int id)
    {
        var promotion = await _context.Promotions.FindAsync(id);
        if (promotion == null)
            return NotFound();

        _context.Promotions.Remove(promotion);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}



