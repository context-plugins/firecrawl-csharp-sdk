using Firecrawl.Core.Authentication;
using Firecrawl.Core.Authentication.Bearer;

namespace Firecrawl;

internal sealed class AuthSchemes
{
    public IAuthScheme BearerAuth { get; }

    public AuthSchemes(FirecrawlClientOptions options)
    {
        BearerAuth = BearerAuthScheme.Create(options.BearerAuth);
    }
}
