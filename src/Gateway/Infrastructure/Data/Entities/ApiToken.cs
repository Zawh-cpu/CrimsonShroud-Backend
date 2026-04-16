using System.ComponentModel.DataAnnotations;

namespace Gateway.Infrastructure.Data.Entities;

public class ApiToken
{
    [Key]
    public Guid Id { get; set; }
    
    [Required]
    public required Guid UserId { get; set; }
    
    [Required]
    [MaxLength(64)]
    public required string Token { get; set; }
    public required UInt64 Rights { get; set; }
    
    [Required]
    public required DateTime Issued { get; set; }
    
    [Required]
    public required DateTime Expires { get; set; }
    
    public bool IsRevoked { get; set; }
}