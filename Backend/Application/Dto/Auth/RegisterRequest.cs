using System.ComponentModel.DataAnnotations;

namespace Application.Dto.Auth
{
    public record RegisterRequest
    {
        [Required]
        public string Username { get; init; } = default!;

        [Required, EmailAddress]
        public string Email { get; init; } = default!;

        [Required]
        public string Password { get; init; } = default!;
    }
}
