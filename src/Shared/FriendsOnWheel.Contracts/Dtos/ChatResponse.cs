namespace FriendsOnWheel.Contracts.Dtos;

public class ChatResponse
{
    public string Reply { get; set; } = string.Empty;

    public string? ConversationId { get; set; }

    public string? Model { get; set; }
}
