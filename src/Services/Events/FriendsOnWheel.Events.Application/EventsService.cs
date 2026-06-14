using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;
using FriendsOnWheel.Events.Domain;
using FriendsOnWheel.Persistence;
using FriendsOnWheel.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace FriendsOnWheel.Events.Application;

public class EventsService : IEventsService
{
    private readonly AppDbContext _dbContext;
    private readonly INotificationsClient _notificationsClient;

    public EventsService(AppDbContext dbContext, INotificationsClient notificationsClient)
    {
        _dbContext = dbContext;
        _notificationsClient = notificationsClient;
    }

    public async Task<IReadOnlyList<EventDto>> ListEventsForUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        _ = userId;

        return await _dbContext.Events
            .AsNoTracking()
            .OrderBy(x => x.StartsAt)
            .Select(x => new EventDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Location = x.Location,
                StartsAt = x.StartsAt,
                EndsAt = x.EndsAt,
                CreatedByUserId = x.CreatedByUserId,
                CreatedAt = x.CreatedAt,
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EventDto>> ListEventsNearLocationAsync(
        string location,
        CancellationToken cancellationToken = default)
    {
        var normalizedLocation = location.Trim();

        return await _dbContext.Events
            .AsNoTracking()
            .Where(x => x.Location != null &&
                        EF.Functions.Like(x.Location, $"%{normalizedLocation}%"))
            .OrderBy(x => x.StartsAt)
            .Select(x => new EventDto
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                Location = x.Location,
                StartsAt = x.StartsAt,
                EndsAt = x.EndsAt,
                CreatedByUserId = x.CreatedByUserId,
                CreatedAt = x.CreatedAt,
            })
            .ToListAsync(cancellationToken);
    }

    public async Task<EventDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is null ? null : MapToDto(entity);
    }

    public async Task<EventDto> CreateAsync(
        CreateEventRequest request,
        Guid createdByUserId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var entity = new EventEntity
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Location = request.Location?.Trim(),
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt,
            CreatedByUserId = createdByUserId,
            CreatedAt = now,
            UpdatedAt = now,
        };

        _dbContext.Events.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<EventDto?> UpdateAsync(
        Guid id,
        UpdateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Events.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            return null;
        }

        entity.Title = request.Title.Trim();
        entity.Description = request.Description?.Trim();
        entity.Location = request.Location?.Trim();
        entity.StartsAt = request.StartsAt;
        entity.EndsAt = request.EndsAt;
        entity.UpdatedAt = DateTimeOffset.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await _dbContext.Events.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        _dbContext.Events.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<IReadOnlyList<EventInvitationDto>> SendInvitationsAsync(
        Guid eventId,
        IReadOnlyList<Guid> userIds,
        CancellationToken cancellationToken = default)
    {
        var eventEntity = await _dbContext.Events
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == eventId, cancellationToken)
            ?? throw new KeyNotFoundException($"Event '{eventId}' was not found.");

        if (userIds.Count == 0)
        {
            return [];
        }

        var distinctUserIds = userIds.Distinct().ToList();
        var users = await _dbContext.Users
            .AsNoTracking()
            .Where(x => distinctUserIds.Contains(x.Id) && x.Status == UserStatus.Approved)
            .ToListAsync(cancellationToken);

        var existingUserIds = await _dbContext.EventInvitations
            .AsNoTracking()
            .Where(x => x.EventId == eventId && distinctUserIds.Contains(x.UserId))
            .Select(x => x.UserId)
            .ToListAsync(cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var createdInvitations = new List<EventInvitationEntity>();

        foreach (var user in users)
        {
            if (existingUserIds.Contains(user.Id))
            {
                continue;
            }

            var invitation = new EventInvitationEntity
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                UserId = user.Id,
                Status = InvitationStatus.Sent,
                SentAt = now,
            };

            createdInvitations.Add(invitation);
            _dbContext.EventInvitations.Add(invitation);

            await _notificationsClient.SendEventInvitationAsync(
                new EventInvitationNotificationRequest
                {
                    ToEmail = user.Email,
                    DisplayName = user.DisplayName,
                    EventTitle = eventEntity.Title,
                    EventLocation = eventEntity.Location,
                    StartsAt = eventEntity.StartsAt,
                    EndsAt = eventEntity.EndsAt,
                },
                cancellationToken);
        }

        if (createdInvitations.Count > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return createdInvitations
            .Select(x => new EventInvitationDto
            {
                Id = x.Id,
                EventId = x.EventId,
                UserId = x.UserId,
                UserEmail = users.First(u => u.Id == x.UserId).Email,
                Status = x.Status,
                SentAt = x.SentAt,
                RespondedAt = x.RespondedAt,
            })
            .ToList();
    }

    private static EventDto MapToDto(EventEntity entity) => new()
    {
        Id = entity.Id,
        Title = entity.Title,
        Description = entity.Description,
        Location = entity.Location,
        StartsAt = entity.StartsAt,
        EndsAt = entity.EndsAt,
        CreatedByUserId = entity.CreatedByUserId,
        CreatedAt = entity.CreatedAt,
    };
}
