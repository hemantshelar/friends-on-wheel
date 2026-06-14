using System.Security.Claims;
using System.Text;
using FriendsOnWheel.Contracts.Auth;
using FriendsOnWheel.Contracts.Enums;
using FriendsOnWheel.Contracts.Extensions;
using FriendsOnWheel.Contracts.Options;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Microsoft.Extensions.Hosting;

public static class AuthenticationExtensions
{
    public const string ApprovedUserPolicy = FoWPolicies.ApprovedUser;

    public const string AdminOnlyPolicy = FoWPolicies.AdminOnly;

    public static AuthenticationBuilder AddFriendsOnWheelAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddFriendsOnWheelOptions(configuration);

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                $"Configuration section '{JwtOptions.SectionName}' is missing or invalid.");

        services.AddAuthorizationBuilder()
            .AddPolicy(ApprovedUserPolicy, policy => policy
                .RequireAuthenticatedUser()
                .RequireAssertion(context =>
                {
                    if (context.User.IsInRole(UserRole.Admin.ToString()))
                    {
                        return true;
                    }

                    var status = context.User.FindFirstValue(FoWClaimTypes.UserStatus);
                    return string.Equals(status, UserStatus.Approved.ToString(), StringComparison.OrdinalIgnoreCase);
                }))
            .AddPolicy(AdminOnlyPolicy, policy => policy
                .RequireAuthenticatedUser()
                .RequireRole(UserRole.Admin.ToString()));

        return services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = !string.IsNullOrWhiteSpace(jwtOptions.Issuer),
                    ValidateAudience = !string.IsNullOrWhiteSpace(jwtOptions.Audience),
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtOptions.SigningKey)),
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    ClockSkew = TimeSpan.FromMinutes(1),
                };
            });
    }
}
