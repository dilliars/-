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
public class PaymentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PaymentsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetPayments()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId!);
        
        IQueryable<Payment> query = _context.Payments
            .Include(p => p.Tariff)
            .Include(p => p.User);

        // Students can only see their own payments
        if (user?.Role == "Ученик")
        {
            query = query.Where(p => p.UserId == userId);
        }

        var payments = await query.ToListAsync();
        return Ok(payments);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> CreatePayment([FromBody] Payment payment)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var user = await _userManager.FindByIdAsync(userId!);
        
        // Только ученики могут создавать платежи для себя, администраторы могут создавать для любого
        if (user?.Role == "Ученик" && payment.UserId != userId)
        {
            return Forbid();
        }

        var tariff = await _context.Tariffs.FindAsync(payment.TariffId);
        if (tariff == null)
            return BadRequest("Invalid tariff");

        payment.UserId = user?.Role == "Ученик" ? userId! : payment.UserId;
        payment.ValidFrom = DateTime.UtcNow;
        payment.ValidTo = DateTime.UtcNow.AddDays(tariff.ValidityDays);
        payment.RemainingClasses = tariff.NumberOfClasses;
        payment.PaymentDate = DateTime.UtcNow;
        if (string.IsNullOrEmpty(payment.Status))
        {
            payment.Status = "Оплачено";
        }
        if (string.IsNullOrEmpty(payment.PaymentMethod))
        {
            payment.PaymentMethod = "Онлайн";
        }

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();
        
        var createdPayment = await _context.Payments
            .Include(p => p.Tariff)
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == payment.Id);
            
        return CreatedAtAction(nameof(GetPayment), new { id = payment.Id }, createdPayment);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPayment(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var payment = await _context.Payments
            .Include(p => p.Tariff)
            .Include(p => p.User)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (payment == null)
            return NotFound();

        if (payment.UserId != userId && User.FindFirstValue("Role") == "Ученик")
            return Forbid();

        return Ok(payment);
    }
}



