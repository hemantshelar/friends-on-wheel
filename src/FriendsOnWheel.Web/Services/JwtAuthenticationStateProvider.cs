using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace FriendsOnWheel.Web.Services;

public sealed class JwtAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly TokenService _tokenService;

    public JwtAuthenticationStateProvider(TokenService tokenService)
    {
        _tokenService = tokenService;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _tokenService.GetTokenAsync();
        if (string.IsNullOrWhiteSpace(token))
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        try
        {
            var principal = _tokenService.ParsePrincipal(token);
            return new AuthenticationState(principal ?? new ClaimsPrincipal(new ClaimsIdentity()));
        }
        catch
        {
            await _tokenService.ClearAsync();
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }
    }

    public void NotifyStateChanged()
    {
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }
}
