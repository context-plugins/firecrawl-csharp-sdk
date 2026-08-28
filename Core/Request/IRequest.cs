using System.Net.Http;

namespace Firecrawl.Core.Request;

internal interface IRequest
{
    HttpContent Get();

    bool CanRetry { get; }
}