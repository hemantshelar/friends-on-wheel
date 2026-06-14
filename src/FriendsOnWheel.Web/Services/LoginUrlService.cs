using FriendsOnWheel.Web.Options;
using Microsoft.Extensions.Options;

namespace FriendsOnWheel.Web.Services;

public sealed class LoginUrlService
{
    private readonly GatewayOptions _gatewayOptions;
    private readonly WebOptions _webOptions;

    public LoginUrlService(
        IOptions<GatewayOptions> gatewayOptions,
        IOptions<WebOptions> webOptions)
    {
        _gatewayOptions = gatewayOptions.Value;
        _webOptions = webOptions.Value;
    }

    public string GetGoogleLoginUrl()
    {
        if (!string.IsNullOrWhiteSpace(_webOptions.IdentityBaseUrl))
        {
            return $"{_webOptions.IdentityBaseUrl.TrimEnd('/')}/auth/google/login";
        }

        return $"{_gatewayOptions.BaseUrl.TrimEnd('/')}/api/identity/auth/google/login";
    }
}
