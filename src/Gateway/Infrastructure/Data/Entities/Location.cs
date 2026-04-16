using System.ComponentModel.DataAnnotations;

namespace Gateway.Infrastructure.Data.Entities;

public class Location
{
    [Key]
    [StringLength(24)]
    public required string City { get; set; }
    
    [StringLength(2)]
    public required string Country { get; set; }

    [StringLength(32)]
    public string? Title { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;
}