using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class DeleteBrowserSessionError : ApiError
{
    private readonly Optional<Interact402ErrorModel> _interact402ErrorModelValue;

    private DeleteBrowserSessionError(Optional<Interact402ErrorModel> interact402ErrorModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _interact402ErrorModelValue = interact402ErrorModelValue;
    }

    private static DeleteBrowserSessionError AsInteract402ErrorModel(Interact402ErrorModel value) =>
        new(Optional<Interact402ErrorModel>.Some(value), default);

    private static DeleteBrowserSessionError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetInteract402ErrorModel([NotNullWhen(true)] out Interact402ErrorModel? value) =>
        _interact402ErrorModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Interact402ErrorModel, TResult> onInteract402ErrorModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInteract402ErrorModel(out var interact402ErrorModelValue) => onInteract402ErrorModel(
                interact402ErrorModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteBrowserSessionError)} holds no value.")
        };

    public void Match(Action<Interact402ErrorModel> onInteract402ErrorModel, Action<RawError> otherwise)
    {
        if (TryGetInteract402ErrorModel(out var interact402ErrorModelValue)) onInteract402ErrorModel(
            interact402ErrorModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteBrowserSessionError)} holds no value.");
    }

    private static Task<DeleteBrowserSessionError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Interact402ErrorModel>().As(AsInteract402ErrorModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteBrowserSessionError> Response { get; } = new(Create);
}
