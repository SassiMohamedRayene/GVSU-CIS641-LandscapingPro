using System.ComponentModel.DataAnnotations;

namespace LandscapingPro.Entities;

public class Service
{
    public int Id { get; set; }
    [Required, StringLength(80)]
    public string Name { get; set; } = "";
    [Required, StringLength(500)]
    public string Description { get; set; } = "";
    [Range(1, 1000000), Display(Name = "Starting price ($)")]
    public decimal StartingPrice { get; set; }
    public bool Active { get; set; } = true;
}
