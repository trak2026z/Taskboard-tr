using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Auth
{
    public record AuthResponse
    {
        [Required]
        public string Token { get; init; } = default!;
    }
}
