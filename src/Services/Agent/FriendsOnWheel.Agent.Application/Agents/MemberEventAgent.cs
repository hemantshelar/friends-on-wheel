using System.ComponentModel;
using FriendsOnWheel.Agent.Application.Abstractions;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace FriendsOnWheel.Agent.Application.Agents;

/// <summary>
/// Member agent for club event queries. Tools delegate to <see cref="IEventsQueryService"/>.
/// </summary>
public sealed class MemberEventAgent
{
    private readonly IEventsQueryService _events;

    public MemberEventAgent(IEventsQueryService events) => _events = events;

    public static string SystemInstructions => """
        You are the Friends on Wheel event assistant for club rides and gatherings.
        Use the provided tools for factual answers about events. Never invent event details or IDs.

        Tool selection:
        - List events visible to the current member: list_events.
        - Find events near a place: list_events_near_location with a location string.
        - Get one event by id: get_event.

        Response style:
        - Include title, location, start time, and id when listing events.
        - If no events match, say so clearly.

        Workflow handoff:
        - Hand off to the admin assistant when the user asks about membership approval, blocking users, or member lists.
        - Stay on event topics; do not answer membership admin questions yourself when a handoff is available.
        """;

    public AIAgent CreateAgent(IChatClient chatClient) =>
        new ChatClientAgent(chatClient, SystemInstructions, tools: CreateTools(), name: "member-event-agent");

    private IList<AITool> CreateTools() =>
    [
        AIFunctionFactory.Create(ListEvents),
        AIFunctionFactory.Create(ListEventsNearLocation),
        AIFunctionFactory.Create(GetEvent),
    ];

    [Description("List club events available to the current member.")]
    private Task<IReadOnlyList<Contracts.Dtos.EventDto>> ListEvents(
        CancellationToken cancellationToken = default) =>
        _events.ListEventsAsync(cancellationToken);

    [Description("List club events near a location (city, address, or place name).")]
    private Task<IReadOnlyList<Contracts.Dtos.EventDto>> ListEventsNearLocation(
        [Description("Location to search near, e.g. a city or address.")] string location,
        CancellationToken cancellationToken = default) =>
        _events.ListEventsNearLocationAsync(location, cancellationToken);

    [Description("Get one club event by its id.")]
    private Task<Contracts.Dtos.EventDto?> GetEvent(
        [Description("The event id (GUID).")] Guid id,
        CancellationToken cancellationToken = default) =>
        _events.GetEventAsync(id, cancellationToken);
}
