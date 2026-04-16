using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gateway.Infrastructure.Data.Entities;

public class Subscription
{
    [Key] public Guid Id { get; set; }
    
    [ForeignKey(nameof(User))]
    [Required] public required Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    [ForeignKey(nameof(Rate))]
    [Required] public required uint RateId { get; set; }
    public Rate Rate { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; }
    public DateTime PayedUntil { get; set; }

    public bool IsActive { get; set; } = true;
    
    [Required]
    [StringLength(16)]
    public required string Secret { get; set; } = "";
}