using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DanceStudioAPI.Data;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendancesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AttendancesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Тренер,Администратор")]
    public async Task<IActionResult> GetAttendances()
    {
        var attendances = await _context.Attendances
            .Include(a => a.User)
            .Include(a => a.ScheduleItem)
            .ThenInclude(s => s.DanceStyle)
            .ToListAsync();
        return Ok(attendances);
    }

    [HttpPost]
    [Authorize(Roles = "Тренер,Администратор")]
    public async Task<IActionResult> CreateAttendance([FromBody] Attendance attendance)
    {
        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAttendance), new { id = attendance.Id }, attendance);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "Тренер,Администратор")]
    public async Task<IActionResult> GetAttendance(int id)
    {
        var attendance = await _context.Attendances
            .Include(a => a.User)
            .Include(a => a.ScheduleItem)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (attendance == null)
            return NotFound();

        return Ok(attendance);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Тренер,Администратор")]
    public async Task<IActionResult> UpdateAttendance(int id, [FromBody] Attendance attendance)
    {
        if (id != attendance.Id)
            return BadRequest();

        _context.Entry(attendance).State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return NoContent();
    }
}



