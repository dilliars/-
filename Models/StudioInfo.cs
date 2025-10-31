namespace DanceStudioAPI.Models;

public class StudioInfo
{
    public int Id { get; set; }
    public string StudioName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Mission { get; set; } = string.Empty;
    public string Values { get; set; } = string.Empty;
    public string WorkingHours { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
}



