using System.ComponentModel.DataAnnotations;

namespace LandscapingPro.Models;

public class AccountForm
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";
    [Required, StringLength(128, MinimumLength = 8), DataType(DataType.Password)]
    public string Password { get; set; } = "";
}

public class RequestForm
{
    public int ServiceId { get; set; }
    [Required, StringLength(200), Display(Name = "Property address")]
    public string Address { get; set; } = "";
    [Required, StringLength(1500), Display(Name = "Project details")]
    public string Details { get; set; } = "";
    [Required, Display(Name = "Preferred date and time")]
    public DateTime? PreferredAt { get; set; }
}
