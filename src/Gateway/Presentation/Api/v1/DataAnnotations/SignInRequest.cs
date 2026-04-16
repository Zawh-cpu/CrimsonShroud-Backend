using System.ComponentModel.DataAnnotations;

namespace Gateway.Presentation.Api.v1.DataAnnotations;

public class SignInRequest
{
    [Required]
    public required string Login { get; set; }
    
    [Required]
    public required string Password { get; set; }
}