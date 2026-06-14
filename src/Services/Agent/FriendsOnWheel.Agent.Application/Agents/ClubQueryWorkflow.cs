using FriendsOnWheel.Agent.Application.Abstractions;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace FriendsOnWheel.Agent.Application.Agents;

/// <summary>
/// Composes admin user and member event agents into a handoff workflow for club queries.
/// </summary>
public static class ClubQueryWorkflow
{
    public static string SystemInstructions => """
        You orchestrate Friends on Wheel club queries with handoffs between assistants.
        Start with the admin assistant for membership and user-status questions.
        Hand off to the event assistant for rides, events, locations, and schedules.

        Typical requests:
        - "How many pending members?" → admin assistant with list_users.
        - "What events are near Austin?" → event assistant with list_events_near_location.
        - "Approve user X and show upcoming rides" → admin first, then hand off for events.

        Provide one coherent final answer. Never invent user or event data.
        """;

    public static AIAgent BuildAgent(
        IChatClient chatClient,
        IUsersQueryService usersQuery,
        IEventsQueryService eventsQuery)
    {
        var adminAgent = new AdminUserAgent(usersQuery).CreateAgent(chatClient);
        var eventAgent = new MemberEventAgent(eventsQuery).CreateAgent(chatClient);

#pragma warning disable MAAIW001
        var workflow = AgentWorkflowBuilder
            .CreateHandoffBuilderWith(adminAgent)
            .WithHandoff(
                adminAgent,
                eventAgent,
                "Hand off when the user asks about events, rides, locations, schedules, or gatherings.")
            .WithHandoff(
                eventAgent,
                adminAgent,
                "Hand off when the user asks about membership, user approval, blocking, or member lists.")
            .Build();
#pragma warning restore MAAIW001

        return workflow.AsAIAgent(name: "club-query-workflow");
    }
}
