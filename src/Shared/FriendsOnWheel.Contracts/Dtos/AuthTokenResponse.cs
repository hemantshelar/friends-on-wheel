namespace FriendsOnWheel.Contracts.Dtos;

public class AuthTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public DateTimeOffset ExpiresAt { get; set; }
}
