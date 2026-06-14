namespace FriendsOnWheel.Contracts.Dtos;

public class SendEmailRequest
{
    public string ToEmail { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;
}
