using AmazonIotDeviceManagement.Core;
using AmazonIotDeviceManagement.Core.Authentication;
using AmazonIotDeviceManagement.Core.Authentication.ApiKey;

namespace AmazonIotDeviceManagement;

internal sealed class AuthSchemes
{
    public IAuthScheme Hmac { get; }

    public AuthSchemes(AmazonIotDeviceManagementClientOptions options)
    {
        Hmac =
            ApiKeyHeaderScheme.Create(
                "Hmac",
                "Authorization",
                options.HmacProvider,
                options.Hmac ?? EnvironmentVariables.Get("AMAZON_IOT_DEVICE_MANAGEMENT_HMAC"));
    }
}
