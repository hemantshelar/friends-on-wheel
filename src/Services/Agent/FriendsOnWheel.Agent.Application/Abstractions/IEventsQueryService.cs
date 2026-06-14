using FriendsOnWheel.Contracts.Dtos;

namespace FriendsOnWheel.Agent.Application.Abstractions;

public interface IEventsQueryService
{
    Task<IReadOnlyList<EventDto>> ListEventsAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EventDto>> ListEventsNearLocationAsync(
        string location,
        CancellationToken cancellationToken = default);

    Task<EventDto?> GetEventAsync(Guid id, CancellationToken cancellationToken = default);
}
