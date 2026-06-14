using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Contracts.Enums;
using FriendsOnWheel.Contracts.Extensions;
using FriendsOnWheel.Contracts.Options;
using FriendsOnWheel.Identity.Application;
using FriendsOnWheel.Identity.Application.Abstractions;
using FriendsOnWheel.Identity.Infrastructure;
using FriendsOnWheel.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.Services.AddPersistence(builder.Configuration);
builder.Services.AddIdentityApplication();
builder.Services.AddIdentityInfrastructure();

var googleOptions = builder.Configuration
    .GetSection(GoogleAuthOptions.SectionName)
    .Get<GoogleAuthOptions>()!;

var authBuilder = builder.Services.AddFriendsOnWheelAuthentication(builder.Configuration);
authBuilder.AddGoogle(options =>
{
    options.ClientId = googleOptions.ClientId;
    options.ClientSecret = googleOptions.ClientSecret;
});

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
    await authService.SeedAdminsAsync();
}

app.MapGet("/auth/me", async (ClaimsPrincipal user, IAuthService authService, CancellationToken cancellationToken) =>
{
    var userId = GetUserId(user);
    if (userId is null)
    {
        return Results.Unauthorized();
    }

    var currentUser = await authService.GetCurrentUserAsync(userId.Value, cancellationToken);
    return currentUser is null ? Results.NotFound() : Results.Ok(currentUser);
})
.RequireAuthorization()
.WithName("GetCurrentUser");

app.MapGet("/auth/google/login", () =>
    Results.Challenge(
        new AuthenticationProperties { RedirectUri = "/auth/google/callback" },
        [GoogleDefaults.AuthenticationScheme]))
.WithName("GoogleLogin");

app.MapGet("/auth/google/callback", async (
    HttpContext httpContext,
    IAuthService authService,
    CancellationToken cancellationToken) =>
{
    var authenticateResult = await httpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
    if (!authenticateResult.Succeeded || authenticateResult.Principal is null)
    {
        return Results.Unauthorized();
    }

    var token = await authService.HandleGoogleCallbackAsync(
        authenticateResult.Principal,
        cancellationToken);

    var callbackUrl = httpContext.RequestServices
        .GetRequiredService<IConfiguration>()["Web:AuthCallbackUrl"];

    if (!string.IsNullOrWhiteSpace(callbackUrl))
    {
        var redirectUri = Microsoft.AspNetCore.WebUtilities.QueryHelpers.AddQueryString(
            callbackUrl,
            new Dictionary<string, string?>
            {
                ["access_token"] = token.AccessToken,
                ["token_type"] = token.TokenType,
                ["expires_at"] = token.ExpiresAt.ToString("O"),
            });

        return Results.Redirect(redirectUri);
    }

    return Results.Ok(token);
})
.WithName("GoogleCallback");

app.MapPost("/auth/refresh", async (
    ClaimsPrincipal user,
    IAuthService authService,
    CancellationToken cancellationToken) =>
{
    var userId = GetUserId(user);
    if (userId is null)
    {
        return Results.Unauthorized();
    }

    var token = await authService.RefreshTokenAsync(userId.Value, cancellationToken);
    return token is null ? Results.Unauthorized() : Results.Ok(token);
})
.RequireAuthorization()
.WithName("RefreshToken");

app.Run();

static Guid? GetUserId(ClaimsPrincipal user)
{
    var rawUserId = user.FindFirstValue(JwtRegisteredClaimNames.Sub)
        ?? user.FindFirstValue(ClaimTypes.NameIdentifier);

    return Guid.TryParse(rawUserId, out var userId) ? userId : null;
}
