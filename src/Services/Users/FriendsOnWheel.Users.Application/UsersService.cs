using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;
using FriendsOnWheel.Persistence;
using FriendsOnWheel.Persistence.Entities;
using FriendsOnWheel.Users.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace FriendsOnWheel.Users.Application;

public class UsersService : IUsersService
{
    private readonly AppDbContext _dbContext;

    public UsersService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<UserDto>> ListUsersAsync(
        UserStatus? status,
        DateTimeOffset? since,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Users.AsNoTracking().AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(user => user.Status == status.Value);
        }

        if (since.HasValue)
        {
            query = query.Where(user => user.CreatedAt >= since.Value);
        }

        var users = await query
            .OrderByDescending(user => user.CreatedAt)
            .ToListAsync(cancellationToken);

        return users.Select(MapToDto).ToList();
    }

    public async Task<UserDto?> GetUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return user is null ? null : MapToDto(user);
    }

    public async Task<UserDto?> UpdateStatusAsync(
        Guid id,
        UserStatus status,
        CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (user is null)
        {
            return null;
        }

        user.Status = status;
        user.UpdatedAt = DateTimeOffset.UtcNow;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(user);
    }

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
