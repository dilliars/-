using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DanceStudioAPI.Data;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ScheduleItemsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ScheduleItemsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetScheduleItems()
    {
        var schedules = await _context.ScheduleItems
            .Include(s => s.DanceStyle)
            .Include(s => s.Trainer)
            .Where(s => s.IsActive)
            .ToListAsync();
        return Ok(schedules);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetScheduleItem(int id)
    {
        var schedule = await _context.ScheduleItems
            .Include(s => s.DanceStyle)
            .Include(s => s.Trainer)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (schedule == null || !schedule.IsActive)
            return NotFound();

        return Ok(schedule);
    }

    [HttpPost]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> CreateScheduleItem([FromBody] ScheduleItem schedule)
    {
        _context.ScheduleItems.Add(schedule);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetScheduleItem), new { id = schedule.Id }, schedule);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Администратор,Тренер")]
    public async Task<IActionResult> UpdateScheduleItem(int id, [FromBody] ScheduleItem schedule)
    {
        if (id != schedule.Id)
            return BadRequest();

        _context.Entry(schedule).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> DeleteScheduleItem(int id)
    {
        var schedule = await _context.ScheduleItems.FindAsync(id);
        if (schedule == null)
            return NotFound();

        schedule.IsActive = false;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}



