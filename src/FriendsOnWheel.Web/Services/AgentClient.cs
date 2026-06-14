using System.Net.Http.Json;
using FriendsOnWheel.Contracts.Dtos;

namespace FriendsOnWheel.Web.Services;

public sealed class AgentClient
{
    private readonly HttpClient _httpClient;

    public AgentClient(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("AgentApi");
    }

    public async Task<ChatResponse> ChatAsync(
        ChatRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync("chat", request, cancellationToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ChatResponse>(cancellationToken))!;
    }
}
