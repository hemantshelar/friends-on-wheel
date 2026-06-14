using System.ComponentModel.DataAnnotations;

namespace FriendsOnWheel.Contracts.Options;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string SigningKey { get; set; } = string.Empty;

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public int AccessTokenMinutes { get; set; } = 60;
}
