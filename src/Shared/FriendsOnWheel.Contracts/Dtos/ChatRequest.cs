namespace FriendsOnWheel.Contracts.Dtos;

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;

    public string? ConversationId { get; set; }

    public List<ChatMessageDto>? Messages { get; set; }

    public List<ChatMessageDto>? History { get; set; }
}
