using System.Net.Http.Json;
using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;

namespace FriendsOnWheel.Web.Services;

public sealed class ApiClient
{
    private readonly HttpClient _httpClient;

    public ApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("GatewayApi");
    }

    public async Task<UserDto?> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("api/identity/auth/me", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>(cancellationToken);
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(
        UserStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var path = status.HasValue
            ? $"api/users?status={Uri.EscapeDataString(status.Value.ToString())}"
            : "api/users";

        using var response = await _httpClient.GetAsync(path, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IReadOnlyList<UserDto>>(cancellationToken)
            ?? Array.Empty<UserDto>();
    }

    public async Task<UserDto?> UpdateUserStatusAsync(
        Guid id,
        UserStatus status,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PatchAsJsonAsync(
            $"api/users/{id}/status",
            new UpdateUserStatusRequest { Status = status },
            cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>(cancellationToken);
    }

    public async Task<IReadOnlyList<EventDto>> GetEventsAsync(CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync("api/events/", cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IReadOnlyList<EventDto>>(cancellationToken)
            ?? Array.Empty<EventDto>();
    }

    public async Task<EventDto?> GetEventAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.GetAsync($"api/events/{id}", cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<EventDto>(cancellationToken);
    }

    public async Task<EventDto> CreateEventAsync(
        CreateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/events/", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<EventDto>(cancellationToken))!;
    }

    public async Task<EventDto?> UpdateEventAsync(
        Guid id,
        UpdateEventRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PutAsJsonAsync($"api/events/{id}", request, cancellationToken);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<EventDto>(cancellationToken);
    }

    public async Task<bool> DeleteEventAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.DeleteAsync($"api/events/{id}", cancellationToken);
        return response.IsSuccessStatusCode;
    }

    public async Task<IReadOnlyList<EventInvitationDto>> SendInvitationsAsync(
        Guid eventId,
        IReadOnlyList<Guid> userIds,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            $"api/events/{eventId}/invitations",
            new SendInvitationsRequest { UserIds = userIds },
            cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return Array.Empty<EventInvitationDto>();
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<IReadOnlyList<EventInvitationDto>>(cancellationToken)
            ?? Array.Empty<EventInvitationDto>();
    }
}
