using Microsoft.Extensions.AI;

namespace FriendsOnWheel.Agent.Application.Abstractions;

public interface IChatClientFactory
{
    IChatClient CreateChatClient();
}
