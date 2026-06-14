using System.Net.Http.Json;
using FriendsOnWheel.Agent.Application.Abstractions;
using FriendsOnWheel.Contracts.Dtos;
using Microsoft.AspNetCore.Http;

namespace FriendsOnWheel.Agent.Infrastructure.Services;

public sealed class EventsQueryService(
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor) : IEventsQueryService
{
    public async Task<IReadOnlyList<EventDto>> ListEventsAsync(CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, "/events/");
        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<IReadOnlyList<EventDto>>(cancellationToken)
            ?? Array.Empty<EventDto>();
    }

    public async Task<IReadOnlyList<EventDto>> ListEventsNearLocationAsync(
        string location,
        CancellationToken cancellationToken = default)
    {
        var path = $"/events/near?location={Uri.EscapeDataString(location)}";
        using var request = CreateRequest(HttpMethod.Get, path);
        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<IReadOnlyList<EventDto>>(cancellationToken)
            ?? Array.Empty<EventDto>();
    }

    public async Task<EventDto?> GetEventAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, $"/events/{id}");
        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<EventDto>(cancellationToken);
    }

    private HttpRequestMessage CreateRequest(HttpMethod method, string path)
    {
        var request = new HttpRequestMessage(method, path);
        ForwardAuthorization(request);
        return request;
    }

    private void ForwardAuthorization(HttpRequestMessage request)
    {
        var authorization = httpContextAccessor.HttpContext?.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrWhiteSpace(authorization))
        {
            request.Headers.TryAddWithoutValidation("Authorization", authorization);
        }
    }
}
