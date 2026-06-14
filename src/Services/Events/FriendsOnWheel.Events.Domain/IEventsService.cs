using FriendsOnWheel.Contracts.Dtos;

namespace FriendsOnWheel.Events.Domain;

public interface IEventsService
{
    Task<IReadOnlyList<EventDto>> ListEventsForUserAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EventDto>> ListEventsNearLocationAsync(string location, CancellationToken cancellationToken = default);

    Task<EventDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<EventDto> CreateAsync(CreateEventRequest request, Guid createdByUserId, CancellationToken cancellationToken = default);

    Task<EventDto?> UpdateAsync(Guid id, UpdateEventRequest request, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EventInvitationDto>> SendInvitationsAsync(
        Guid eventId,
        IReadOnlyList<Guid> userIds,
        CancellationToken cancellationToken = default);
}
