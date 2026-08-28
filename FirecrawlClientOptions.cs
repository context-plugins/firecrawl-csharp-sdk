using System.Collections.Generic;
using Firecrawl.Core.Configuration;
using Firecrawl.Core.Hooks;
using Firecrawl.Servers;

namespace Firecrawl;

public class FirecrawlClientOptions
{
    public ServerEnvironment Environment { get; set; } = ServerEnvironment.Default();
    public RetryOptions Retry { get; set; } = RetryOptions.Default();
    public LoggingOptions Logging { get; set; } = new();
    public ServerOptions Server { get; set; } = new();
    public IReadOnlyList<SdkHook> Hooks { get; set; } = [];
    public string? BearerAuth { get; set; }
}
