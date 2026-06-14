using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Options;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FriendsOnWheel.Web.Services;

public sealed class TokenService
{
    private const string CookieName = "fow_auth";

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDataProtector _protector;
    private readonly JwtOptions _jwtOptions;
    private string? _cachedToken;

    public TokenService(
        IHttpContextAccessor httpContextAccessor,
        IDataProtectionProvider dataProtectionProvider,
        IOptions<JwtOptions> jwtOptions)
    {
        _httpContextAccessor = httpContextAccessor;
        _protector = dataProtectionProvider.CreateProtector("FriendsOnWheel.Web.AuthToken");
        _jwtOptions = jwtOptions.Value;
    }

    public Task SetTokenAsync(AuthTokenResponse token, CancellationToken cancellationToken = default)
    {
        var httpContext = _httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("No HTTP context is available.");

        var protectedValue = _protector.Protect(token.AccessToken);
        httpContext.Response.Cookies.Append(
            CookieName,
            protectedValue,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = httpContext.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = token.ExpiresAt.UtcDateTime,
            });

        _cachedToken = token.AccessToken;
        return Task.CompletedTask;
    }

    public Task<string?> GetTokenAsync(CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(_cachedToken))
        {
            return Task.FromResult<string?>(_cachedToken);
        }

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is null || !httpContext.Request.Cookies.TryGetValue(CookieName, out var protectedValue))
        {
            return Task.FromResult<string?>(null);
        }

        try
        {
            _cachedToken = _protector.Unprotect(protectedValue);
            return Task.FromResult<string?>(_cachedToken);
        }
        catch
        {
            return Task.FromResult<string?>(null);
        }
    }

    public Task ClearAsync(CancellationToken cancellationToken = default)
    {
        _cachedToken = null;

        var httpContext = _httpContextAccessor.HttpContext;
        if (httpContext is not null)
        {
            httpContext.Response.Cookies.Delete(CookieName);
        }

        return Task.CompletedTask;
    }

    public ClaimsPrincipal? ParsePrincipal(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        var parameters = new TokenValidationParameters
        {
            ValidateIssuer = !string.IsNullOrWhiteSpace(_jwtOptions.Issuer),
            ValidateAudience = !string.IsNullOrWhiteSpace(_jwtOptions.Audience),
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SigningKey)),
            ValidIssuer = _jwtOptions.Issuer,
            ValidAudience = _jwtOptions.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
        };

        var handler = new JwtSecurityTokenHandler();
        return handler.ValidateToken(token, parameters, out _);
    }
}
