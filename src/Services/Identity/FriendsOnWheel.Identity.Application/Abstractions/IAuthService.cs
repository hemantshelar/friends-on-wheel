using FriendsOnWheel.Contracts.Dtos;
using System.Security.Claims;

namespace FriendsOnWheel.Identity.Application.Abstractions;

public interface IAuthService
{
    Task SeedAdminsAsync(CancellationToken cancellationToken = default);

    Task<AuthTokenResponse> HandleGoogleCallbackAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default);

    Task<UserDto?> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<AuthTokenResponse?> RefreshTokenAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
