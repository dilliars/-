using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DanceStudioAPI.Data;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TariffsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TariffsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetTariffs()
    {
        var tariffs = await _context.Tariffs
            .Where(t => t.IsActive)
            .ToListAsync();
        return Ok(tariffs);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTariff(int id)
    {
        var tariff = await _context.Tariffs.FindAsync(id);
        if (tariff == null || !tariff.IsActive)
            return NotFound();

        return Ok(tariff);
    }

    [HttpPost]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> CreateTariff([FromBody] Tariff tariff)
    {
        _context.Tariffs.Add(tariff);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetTariff), new { id = tariff.Id }, tariff);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> UpdateTariff(int id, [FromBody] Tariff tariff)
    {
        if (id != tariff.Id)
            return BadRequest();

        _context.Entry(tariff).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> DeleteTariff(int id)
    {
        var tariff = await _context.Tariffs.FindAsync(id);
        if (tariff == null)
            return NotFound();

        tariff.IsActive = false;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}



