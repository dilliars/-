using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DanceStudioAPI.Data;
using DanceStudioAPI.Models;

namespace DanceStudioAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudioInfoController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StudioInfoController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetStudioInfo()
    {
        var info = await _context.StudioInfo.FirstOrDefaultAsync();
        
        if (info == null)
        {
            // Create default studio info
            info = new StudioInfo
            {
                StudioName = "Танцевальная Студия",
                Address = "ул. Примерная, д. 1",
                Phone = "+7 (999) 123-45-67",
                Email = "info@dance-studio.com",
                Description = "Лучшая танцевальная студия",
                Mission = "Обучение танцам всех желающих",
                Values = "Современность, Творчество, Развитие",
                WorkingHours = "Пн-Вс: 9:00-21:00"
            };
            _context.StudioInfo.Add(info);
            await _context.SaveChangesAsync();
        }

        return Ok(info);
    }

    [HttpPut]
    [Authorize(Roles = "Администратор")]
    public async Task<IActionResult> UpdateStudioInfo([FromBody] StudioInfo info)
    {
        var existingInfo = await _context.StudioInfo.FirstOrDefaultAsync();
        
        if (existingInfo == null)
        {
            _context.StudioInfo.Add(info);
        }
        else
        {
            _context.Entry(existingInfo).CurrentValues.SetValues(info);
            existingInfo.LastUpdated = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return Ok(existingInfo ?? info);
    }
}



