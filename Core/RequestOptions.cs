using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Firecrawl.Core.Hooks;

namespace Firecrawl.Core;

public sealed record RequestOptions
{
    public LogLevel? LogLevel { get; init; }

    public IReadOnlyList<SdkHook>? Hooks { get; init; }
}
