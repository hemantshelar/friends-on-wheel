using System.Net.Http.Json;
using FriendsOnWheel.Agent.Application.Abstractions;
using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;
using Microsoft.AspNetCore.Http;

namespace FriendsOnWheel.Agent.Infrastructure.Services;

public sealed class UsersQueryService(
    HttpClient httpClient,
    IHttpContextAccessor httpContextAccessor) : IUsersQueryService
{
    public async Task<IReadOnlyList<UserDto>> ListUsersAsync(
        UserStatus? status = null,
        DateTimeOffset? since = null,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (status.HasValue)
        {
            query.Add($"status={Uri.EscapeDataString(status.Value.ToString())}");
        }

        if (since.HasValue)
        {
            query.Add($"since={Uri.EscapeDataString(since.Value.ToString("O"))}");
        }

        var path = query.Count == 0 ? "/users" : $"/users?{string.Join('&', query)}";
        using var request = CreateRequest(HttpMethod.Get, path);
        using var response = await httpClient.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<IReadOnlyList<UserDto>>(cancellationToken)
            ?? Array.Empty<UserDto>();
    }

    public async Task<UserDto?> GetUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Get, $"/users/{id}");
        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>(cancellationToken);
    }

    public async Task<UserDto?> UpdateUserStatusAsync(
        Guid id,
        UserStatus status,
        CancellationToken cancellationToken = default)
    {
        using var request = CreateRequest(HttpMethod.Patch, $"/users/{id}/status");
        request.Content = JsonContent.Create(new UpdateUserStatusRequest { Status = status });

        using var response = await httpClient.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserDto>(cancellationToken);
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
