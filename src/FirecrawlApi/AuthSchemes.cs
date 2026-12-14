using FirecrawlApi.Core;
using FirecrawlApi.Core.Authentication;
using FirecrawlApi.Core.Authentication.Bearer;

namespace FirecrawlApi;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }

    public AuthSchemes(FirecrawlApiClientOptions options)
    {
        BearerAuth =
            BearerAuthScheme.Create(
                "BearerAuth",
                options.BearerAuthProvider,
                options.BearerAuth ?? EnvironmentVariables.Get("FIRECRAWL_API_BEARER_AUTH"));
    }
}
