using System.ComponentModel.DataAnnotations;

namespace LandscapingPro.Entities;

public enum RequestStatus { Pending, Quoted, Accepted, Declined, Scheduled, Completed }

// One record follows a single service from the first request to the completed job.
public class ServiceRequest
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
    [Required, StringLength(200)]
    public string Address { get; set; } = "";
    [Required, StringLength(1500)]
    public string Details { get; set; } = "";
    [Display(Name = "Preferred date and time")]
    public DateTime PreferredAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    [ConcurrencyCheck]
    public RequestStatus Status { get; set; }
    public decimal? QuotePrice { get; set; }
    public string? QuoteNotes { get; set; }
    public DateTime? AppointmentAt { get; set; }
    public int? DurationMinutes { get; set; }
}
