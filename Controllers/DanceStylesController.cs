using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DanceStudioAPI.Data;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DanceStylesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DanceStylesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetDanceStyles()
    {
        var styles = await _context.DanceStyles
            .Where(s => s.IsActive)
            .ToListAsync();
        return Ok(styles);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetDanceStyle(int id)
    {
        var style = await _context.DanceStyles.FindAsync(id);
        if (style == null || !style.IsActive)
            return NotFound();

        return Ok(style);
    }

    [HttpPost]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> CreateDanceStyle([FromBody] DanceStyle style)
    {
        _context.DanceStyles.Add(style);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetDanceStyle), new { id = style.Id }, style);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> UpdateDanceStyle(int id, [FromBody] DanceStyle style)
    {
        if (id != style.Id)
            return BadRequest();

        _context.Entry(style).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> DeleteDanceStyle(int id)
    {
        var style = await _context.DanceStyles.FindAsync(id);
        if (style == null)
            return NotFound();

        style.IsActive = false;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}



