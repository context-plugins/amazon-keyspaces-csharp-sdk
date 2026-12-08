using AmazonKeyspaces.Core;
using AmazonKeyspaces.Core.Authentication;
using AmazonKeyspaces.Core.Authentication.ApiKey;

namespace AmazonKeyspaces;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonKeyspacesClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_KEYSPACES_SIGV4"));
    }
}
