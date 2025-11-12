using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Auth
{
    public record LoginRequest
    {
        [Required, EmailAddress]
        public string Email { get; init; } = default!;

        [Required]
        public string Password { get; init; } = default!;
    }
}
