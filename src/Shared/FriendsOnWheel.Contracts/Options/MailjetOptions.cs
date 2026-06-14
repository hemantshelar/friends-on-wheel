namespace FriendsOnWheel.Contracts.Options;

public class MailjetOptions
{
    public const string SectionName = "Mailjet";

    public string ApiKey { get; set; } = string.Empty;

    public string ApiSecret { get; set; } = string.Empty;

    public string FromEmail { get; set; } = string.Empty;

    public string FromName { get; set; } = string.Empty;
}
