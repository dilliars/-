using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using DanceStudioAPI.Data;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ReviewsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetReviews()
    {
        var reviews = await _context.Reviews
            .Where(r => r.IsApproved)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
        return Ok(reviews);
    }

    [HttpPost]
    [Authorize(Roles = "Ученик")]
    public async Task<IActionResult> CreateReview([FromBody] Review review)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        review.UserId = userId!;
        review.IsApproved = false;
        review.CreatedAt = DateTime.UtcNow;

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetReview), new { id = review.Id }, review);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
            return NotFound();

        if (!review.IsApproved && User.FindFirstValue("Role") != "Администратор")
            return NotFound();

        return Ok(review);
    }

    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> ApproveReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
            return NotFound();

        review.IsApproved = true;
        review.ApprovedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return Ok(review);
    }

    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> RejectReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null)
            return NotFound();

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}



