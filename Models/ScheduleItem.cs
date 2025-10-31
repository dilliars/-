namespace DanceStudioAPI.Models;

public class ScheduleItem
{
    public int Id { get; set; }
    public int DanceStyleId { get; set; }
    public string? TrainerId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int MaxParticipants { get; set; } = 15;
    public string? Description { get; set; }
    public bool IsRecurring { get; set; } = true;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public DanceStyle DanceStyle { get; set; } = null!;
    public ApplicationUser? Trainer { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}



