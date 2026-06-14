using System.Net.Http.Headers;
using Microsoft.AspNetCore.Components.Authorization;

namespace FriendsOnWheel.Web.Services;

public sealed class JwtDelegatingHandler : DelegatingHandler
{
    private readonly TokenService _tokenService;

    public JwtDelegatingHandler(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = await _tokenService.GetTokenAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
