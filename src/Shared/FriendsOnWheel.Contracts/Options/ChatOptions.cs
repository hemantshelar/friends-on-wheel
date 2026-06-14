namespace FriendsOnWheel.Contracts.Options;

public class ChatOptions
{
    public const string SectionName = "Chat";

    public string Provider { get; set; } = "OpenAI";

    public string Endpoint { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string ApiKey { get; set; } = string.Empty;
}
