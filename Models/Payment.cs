namespace DanceStudioBlazor.Models;

public class Payment
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int TariffId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; } = "Наличные";
    public string Status { get; set; } = "Оплачено";
    public string? TransactionId { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public int RemainingClasses { get; set; }
    
    // Navigation properties
    public ApplicationUser? User { get; set; }
    public Tariff? Tariff { get; set; }
}

