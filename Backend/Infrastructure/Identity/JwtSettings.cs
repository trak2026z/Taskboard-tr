namespace Infrastructure.Identity
{
    public class JwtSettings
    {
        public string Key { get; set; } = null!;
        public int ExpiryMinutes { get; set; }
    }
}
