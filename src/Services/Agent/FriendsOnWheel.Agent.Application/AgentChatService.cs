using System.Security.Claims;
using FriendsOnWheel.Agent.Application.Abstractions;
using FriendsOnWheel.Agent.Application.Agents;
using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using FoWChatOptions = FriendsOnWheel.Contracts.Options.ChatOptions;
using FoWChatResponse = FriendsOnWheel.Contracts.Dtos.ChatResponse;

namespace FriendsOnWheel.Agent.Application;

public sealed class AgentChatService(
    IChatClientFactory chatClientFactory,
    IUsersQueryService usersQuery,
    IEventsQueryService eventsQuery,
    IOptions<FoWChatOptions> chatOptions)
{
    public async Task<FoWChatResponse> ChatAsync(
        ChatRequest request,
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        var chatClient = chatClientFactory.CreateChatClient();
        var agent = ResolveAgent(chatClient, user);
        var messages = BuildMessages(request);

        var response = await agent.RunAsync(messages, cancellationToken: cancellationToken);
        var text = response.Text ?? response.ToString();

        return new FoWChatResponse
        {
            Reply = text,
            ConversationId = request.ConversationId,
            Model = chatOptions.Value.Model,
        };
    }

    private AIAgent ResolveAgent(IChatClient chatClient, ClaimsPrincipal user)
    {
        if (user.IsInRole(UserRole.Admin.ToString()))
        {
            return ClubQueryWorkflow.BuildAgent(chatClient, usersQuery, eventsQuery);
        }

        return new MemberEventAgent(eventsQuery).CreateAgent(chatClient);
    }

    private static List<ChatMessage> BuildMessages(ChatRequest request)
    {
        if (request.Messages is { Count: > 0 })
        {
            return request.Messages.Select(ToChatMessage).ToList();
        }

        var messages = new List<ChatMessage>();

        if (request.History is { Count: > 0 })
        {
            messages.AddRange(request.History.Select(ToChatMessage));
        }

        if (!string.IsNullOrWhiteSpace(request.Message))
        {
            messages.Add(new ChatMessage(ChatRole.User, request.Message));
        }

        if (messages.Count == 0)
        {
            throw new ArgumentException("Provide Messages, or Message with optional History.");
        }

        return messages;
    }

    private static ChatMessage ToChatMessage(ChatMessageDto dto)
    {
        var role = dto.Role.Trim().ToLowerInvariant() switch
        {
            "system" => ChatRole.System,
            "assistant" => ChatRole.Assistant,
            "user" => ChatRole.User,
            _ => throw new ArgumentException($"Unsupported chat role '{dto.Role}'."),
        };

        return new ChatMessage(role, dto.Content);
    }
}
