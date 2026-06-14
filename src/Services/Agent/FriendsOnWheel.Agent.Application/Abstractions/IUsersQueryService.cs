using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;

namespace FriendsOnWheel.Agent.Application.Abstractions;

public interface IUsersQueryService
{
    Task<IReadOnlyList<UserDto>> ListUsersAsync(
        UserStatus? status = null,
        DateTimeOffset? since = null,
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetUserAsync(Guid id, CancellationToken cancellationToken = default);

    Task<UserDto?> UpdateUserStatusAsync(
        Guid id,
        UserStatus status,
        CancellationToken cancellationToken = default);
}
