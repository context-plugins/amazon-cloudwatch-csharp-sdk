using AmazonCloudwatch.Core;
using AmazonCloudwatch.Core.Authentication;
using AmazonCloudwatch.Core.Authentication.ApiKey;

namespace AmazonCloudwatch;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCloudwatchClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CLOUDWATCH_SIGV4"));
    }
}
