using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DanceStudioAPI.Data;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public BookingsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetBookings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId!);
        
        IQueryable<Booking> query = _context.Bookings.Include(b => b.ScheduleItem).ThenInclude(s => s.DanceStyle);

        // Students can only see their own bookings
        if (user?.Role == "Ученик")
        {
            query = query.Where(b => b.UserId == userId);
        }

        var bookings = await query.ToListAsync();
        return Ok(bookings);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetBooking(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var booking = await _context.Bookings
            .Include(b => b.ScheduleItem)
            .ThenInclude(s => s.DanceStyle)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
            return NotFound();

        // Students can only see their own bookings
        if (booking.UserId != userId && User.FindFirstValue("Role") == "Ученик")
            return Forbid();

        return Ok(booking);
    }

    [HttpPost]
    [Authorize(Roles = "Ученик,Администратор")]
    public async Task<IActionResult> CreateBooking([FromBody] Booking booking)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        // Check if schedule exists and is active
        var schedule = await _context.ScheduleItems.FindAsync(booking.ScheduleItemId);
        if (schedule == null || !schedule.IsActive)
            return BadRequest("Invalid schedule item");

        // Check if user already has a booking for this schedule
        var existingBooking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.UserId == userId && b.ScheduleItemId == booking.ScheduleItemId && b.Status == "Записан");

        if (existingBooking != null)
            return BadRequest("Already booked for this class");

        // Check available slots
        var currentBookings = await _context.Bookings
            .CountAsync(b => b.ScheduleItemId == booking.ScheduleItemId && b.Status == "Записан");

        if (currentBookings >= schedule.MaxParticipants)
            return BadRequest("Class is full");

        booking.UserId = userId!;
        booking.BookingDate = DateTime.UtcNow;

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, booking);
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelBooking(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var booking = await _context.Bookings.FindAsync(id);

        if (booking == null)
            return NotFound();

        if (booking.UserId != userId && User.FindFirstValue("Role") != "Администратор")
            return Forbid();

        booking.Status = "Отменен";
        await _context.SaveChangesAsync();
        return Ok(booking);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
            return NotFound();

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}



