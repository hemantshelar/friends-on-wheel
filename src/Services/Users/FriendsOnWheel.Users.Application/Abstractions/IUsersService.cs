using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;

namespace FriendsOnWheel.Users.Application.Abstractions;

public interface IUsersService
{
    Task<IReadOnlyList<UserDto>> ListUsersAsync(
        UserStatus? status,
        DateTimeOffset? since,
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetUserAsync(Guid id, CancellationToken cancellationToken = default);

    Task<UserDto?> UpdateStatusAsync(
        Guid id,
        UserStatus status,
        CancellationToken cancellationToken = default);
}
