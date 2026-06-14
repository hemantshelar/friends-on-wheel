using System.ComponentModel;
using FriendsOnWheel.Agent.Application.Abstractions;
using FriendsOnWheel.Contracts.Enums;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace FriendsOnWheel.Agent.Application.Agents;

/// <summary>
/// Admin agent for club membership queries. Tools delegate to <see cref="IUsersQueryService"/>.
/// </summary>
public sealed class AdminUserAgent
{
    private readonly IUsersQueryService _users;

    public AdminUserAgent(IUsersQueryService users) => _users = users;

    public static string SystemInstructions => """
        You are the Friends on Wheel admin assistant for club membership.
        Use the provided tools for factual answers about users and membership status.
        Never invent user details, counts, or IDs.

        Tool selection:
        - List or filter members: list_users (optional status: Pending, Approved, Blocked; optional since date).
        - Look up one member: get_user with their user id.
        - Approve, block, or set pending status: update_user_status.

        Response style:
        - Summarize results clearly with email, display name, role, and status.
        - For membership questions, prefer list_users with the appropriate status filter.

        Workflow handoff:
        - Hand off to the event assistant when the user asks about rides, events, locations, or schedules.
        - Stay on membership topics; do not answer event questions yourself when a handoff is available.
        """;

    public AIAgent CreateAgent(IChatClient chatClient) =>
        new ChatClientAgent(chatClient, SystemInstructions, tools: CreateTools(), name: "admin-user-agent");

    private IList<AITool> CreateTools() =>
    [
        AIFunctionFactory.Create(ListUsers),
        AIFunctionFactory.Create(GetUser),
        AIFunctionFactory.Create(UpdateUserStatus),
    ];

    [Description("List club members, optionally filtered by membership status and registration date.")]
    private Task<IReadOnlyList<Contracts.Dtos.UserDto>> ListUsers(
        [Description("Filter by status: Pending, Approved, or Blocked. Omit for all statuses.")] UserStatus? status = null,
        [Description("Only include users created on or after this UTC timestamp.")] DateTimeOffset? since = null,
        CancellationToken cancellationToken = default) =>
        _users.ListUsersAsync(status, since, cancellationToken);

    [Description("Get one club member by user id.")]
    private Task<Contracts.Dtos.UserDto?> GetUser(
        [Description("The member's user id (GUID).")] Guid id,
        CancellationToken cancellationToken = default) =>
        _users.GetUserAsync(id, cancellationToken);

    [Description("Update a member's membership status (Pending, Approved, or Blocked).")]
    private Task<Contracts.Dtos.UserDto?> UpdateUserStatus(
        [Description("The member's user id (GUID).")] Guid id,
        [Description("New status: Pending, Approved, or Blocked.")] UserStatus status,
        CancellationToken cancellationToken = default) =>
        _users.UpdateUserStatusAsync(id, status, cancellationToken);
}
