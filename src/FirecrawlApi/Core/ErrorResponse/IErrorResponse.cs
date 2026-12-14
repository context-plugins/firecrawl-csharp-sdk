using System.Threading;
using System.Threading.Tasks;
using FirecrawlApi.Core.Models;

namespace FirecrawlApi.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
