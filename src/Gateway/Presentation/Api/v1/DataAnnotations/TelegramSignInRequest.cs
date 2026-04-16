using System.ComponentModel.DataAnnotations;

namespace Gateway.Presentation.Api.v1.DataAnnotations;

public class TelegramSignInRequest
{
    [Required]
    public required long TelegramId { get; set; }
}