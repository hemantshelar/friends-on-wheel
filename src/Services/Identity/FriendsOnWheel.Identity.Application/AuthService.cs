using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;
using FriendsOnWheel.Contracts.Options;
using FriendsOnWheel.Identity.Application.Abstractions;
using FriendsOnWheel.Persistence.Entities;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace FriendsOnWheel.Identity.Application;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IOptions<GovernanceOptions> _governanceOptions;

    public AuthService(
        IUserRepository userRepository,
        IJwtTokenService jwtTokenService,
        IOptions<GovernanceOptions> governanceOptions)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _governanceOptions = governanceOptions;
    }

    public async Task SeedAdminsAsync(CancellationToken cancellationToken = default)
    {
        var adminEmails = GetAdminEmailSet();
        if (adminEmails.Count == 0)
        {
            return;
        }

        var users = await _userRepository.GetByEmailsAsync(adminEmails, cancellationToken);
        foreach (var user in users)
        {
            if (user.Role == UserRole.Admin && user.Status == UserStatus.Approved)
            {
                continue;
            }

            user.Role = UserRole.Admin;
            user.Status = UserStatus.Approved;
            user.UpdatedAt = DateTimeOffset.UtcNow;
            await _userRepository.UpdateAsync(user, cancellationToken);
        }
    }

    public async Task<AuthTokenResponse> HandleGoogleCallbackAsync(
        ClaimsPrincipal principal,
        CancellationToken cancellationToken = default)
    {
        var googleSubjectId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new InvalidOperationException("Google subject id was not found in claims.");

        var email = principal.FindFirst(ClaimTypes.Email)?.Value
            ?? throw new InvalidOperationException("Email was not found in Google claims.");

        var displayName = principal.FindFirst(ClaimTypes.Name)?.Value ?? email;

        var user = await _userRepository.GetByGoogleSubjectIdAsync(googleSubjectId, cancellationToken)
            ?? await _userRepository.GetByEmailAsync(email, cancellationToken);

        if (user is null)
        {
            user = new UserEntity
            {
                Id = Guid.NewGuid(),
                Email = email,
                DisplayName = displayName,
                GoogleSubjectId = googleSubjectId,
                Role = UserRole.User,
                Status = UserStatus.Pending,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            ApplyAdminBootstrap(user);
            await _userRepository.AddAsync(user, cancellationToken);
        }
        else
        {
            var updated = false;

            if (user.GoogleSubjectId != googleSubjectId)
            {
                user.GoogleSubjectId = googleSubjectId;
                updated = true;
            }

            if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
            {
                user.Email = email;
                updated = true;
            }

            if (!string.Equals(user.DisplayName, displayName, StringComparison.Ordinal))
            {
                user.DisplayName = displayName;
                updated = true;
            }

            if (ApplyAdminBootstrap(user))
            {
                updated = true;
            }

            if (updated)
            {
                user.UpdatedAt = DateTimeOffset.UtcNow;
                await _userRepository.UpdateAsync(user, cancellationToken);
            }
        }

        return _jwtTokenService.CreateToken(user);
    }

    public async Task<UserDto?> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        return user is null ? null : MapToDto(user);
    }

    public async Task<AuthTokenResponse?> RefreshTokenAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null || user.Status == UserStatus.Blocked)
        {
            return null;
        }

        return _jwtTokenService.CreateToken(user);
    }

    private bool ApplyAdminBootstrap(UserEntity user)
    {
        if (!IsAdminEmail(user.Email))
        {
            return false;
        }

        var changed = user.Role != UserRole.Admin || user.Status != UserStatus.Approved;
        user.Role = UserRole.Admin;
        user.Status = UserStatus.Approved;
        return changed;
    }

    private HashSet<string> GetAdminEmailSet() =>
        _governanceOptions.Value.AdminEmails
            .Where(email => !string.IsNullOrWhiteSpace(email))
            .Select(email => email.Trim().ToLowerInvariant())
            .ToHashSet(StringComparer.Ordinal);

    private bool IsAdminEmail(string email) =>
        GetAdminEmailSet().Contains(email.Trim().ToLowerInvariant());

    private static UserDto MapToDto(UserEntity user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        DisplayName = user.DisplayName,
        Role = user.Role,
        Status = user.Status,
        CreatedAt = user.CreatedAt
    };
}
