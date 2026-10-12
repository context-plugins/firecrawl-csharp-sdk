using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class ExecuteBrowserCodeError : ApiError
{
    private readonly Optional<InteractExecute402Error1> _interactExecute402Error1Value;

    private ExecuteBrowserCodeError(Optional<InteractExecute402Error1> interactExecute402Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _interactExecute402Error1Value = interactExecute402Error1Value;
    }

    private static ExecuteBrowserCodeError AsInteractExecute402Error1(InteractExecute402Error1 value) =>
        new(Optional<InteractExecute402Error1>.Some(value), default);

    private static ExecuteBrowserCodeError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetInteractExecute402Error1(out InteractExecute402Error1 value) =>
        _interactExecute402Error1Value.TryGetValue(out value);

    private static Task<ExecuteBrowserCodeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<InteractExecute402Error1>().As(AsInteractExecute402Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ExecuteBrowserCodeError> Response { get; } = new(Create);
}
