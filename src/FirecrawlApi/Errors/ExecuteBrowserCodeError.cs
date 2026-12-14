using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class ExecuteBrowserCodeError : ApiError
{
    private readonly Optional<InteractExecute402ErrorExecuteBrowserCode> _interactExecute402ErrorExecuteBrowserCodeValue;

    private ExecuteBrowserCodeError(Optional<InteractExecute402ErrorExecuteBrowserCode> interactExecute402ErrorExecuteBrowserCodeValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _interactExecute402ErrorExecuteBrowserCodeValue = interactExecute402ErrorExecuteBrowserCodeValue;
    }

    private static ExecuteBrowserCodeError AsInteractExecute402ErrorExecuteBrowserCode(InteractExecute402ErrorExecuteBrowserCode value) =>
        new(Optional<InteractExecute402ErrorExecuteBrowserCode>.Some(value), default);

    private static ExecuteBrowserCodeError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetInteractExecute402ErrorExecuteBrowserCode([NotNullWhen(true)] out InteractExecute402ErrorExecuteBrowserCode? value) =>
        _interactExecute402ErrorExecuteBrowserCodeValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InteractExecute402ErrorExecuteBrowserCode, TResult> onInteractExecute402ErrorExecuteBrowserCode,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInteractExecute402ErrorExecuteBrowserCode(
                out var interactExecute402ErrorExecuteBrowserCodeValue) => onInteractExecute402ErrorExecuteBrowserCode(
                interactExecute402ErrorExecuteBrowserCodeValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ExecuteBrowserCodeError)} holds no value.")
        };

    public void Match(Action<InteractExecute402ErrorExecuteBrowserCode> onInteractExecute402ErrorExecuteBrowserCode,
        Action<RawError> otherwise)
    {
        if (TryGetInteractExecute402ErrorExecuteBrowserCode(
            out var interactExecute402ErrorExecuteBrowserCodeValue)) onInteractExecute402ErrorExecuteBrowserCode(
            interactExecute402ErrorExecuteBrowserCodeValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ExecuteBrowserCodeError)} holds no value.");
    }

    private static Task<ExecuteBrowserCodeError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<InteractExecute402ErrorExecuteBrowserCode>().As(
                AsInteractExecute402ErrorExecuteBrowserCode),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ExecuteBrowserCodeError> Response { get; } = new(Create);
}
