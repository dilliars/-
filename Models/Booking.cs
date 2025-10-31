namespace DanceStudioBlazor.Models;

public class Booking
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int ScheduleItemId { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime ScheduledDate { get; set; }
    public string Status { get; set; } = "Активна"; // Активна, Отменена, Завершена
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ApplicationUser? User { get; set; }
    public ScheduleItem? ScheduleItem { get; set; }
}





