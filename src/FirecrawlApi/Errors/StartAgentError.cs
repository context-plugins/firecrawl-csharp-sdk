using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class StartAgentError : ApiError
{
    private readonly Optional<Agent402ErrorStartAgent> _agent402ErrorStartAgentValue;

    private readonly Optional<Agent429ErrorStartAgent> _agent429ErrorStartAgentValue;

    private StartAgentError(Optional<Agent402ErrorStartAgent> agent402ErrorStartAgentValue,
        Optional<Agent429ErrorStartAgent> agent429ErrorStartAgentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _agent402ErrorStartAgentValue = agent402ErrorStartAgentValue;
        _agent429ErrorStartAgentValue = agent429ErrorStartAgentValue;
    }

    private static StartAgentError AsAgent402ErrorStartAgent(Agent402ErrorStartAgent value) =>
        new(Optional<Agent402ErrorStartAgent>.Some(value), default, default);

    private static StartAgentError AsAgent429ErrorStartAgent(Agent429ErrorStartAgent value) =>
        new(default, Optional<Agent429ErrorStartAgent>.Some(value), default);

    private static StartAgentError AsFallback(RawError value) => new(default, default, Optional<RawError>.Some(value));

    public bool TryGetAgent402ErrorStartAgent([NotNullWhen(true)] out Agent402ErrorStartAgent? value) =>
        _agent402ErrorStartAgentValue.TryGetValue(out value);

    public bool TryGetAgent429ErrorStartAgent([NotNullWhen(true)] out Agent429ErrorStartAgent? value) =>
        _agent429ErrorStartAgentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<Agent402ErrorStartAgent, TResult> onAgent402ErrorStartAgent,
        Func<Agent429ErrorStartAgent, TResult> onAgent429ErrorStartAgent,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAgent402ErrorStartAgent(out var agent402ErrorStartAgentValue) => onAgent402ErrorStartAgent(
                agent402ErrorStartAgentValue),
            _ when TryGetAgent429ErrorStartAgent(out var agent429ErrorStartAgentValue) => onAgent429ErrorStartAgent(
                agent429ErrorStartAgentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(StartAgentError)} holds no value.")
        };

    public void Match(Action<Agent402ErrorStartAgent> onAgent402ErrorStartAgent,
        Action<Agent429ErrorStartAgent> onAgent429ErrorStartAgent,
        Action<RawError> otherwise)
    {
        if (TryGetAgent402ErrorStartAgent(out var agent402ErrorStartAgentValue)) onAgent402ErrorStartAgent(
            agent402ErrorStartAgentValue);
        else if (TryGetAgent429ErrorStartAgent(out var agent429ErrorStartAgentValue)) onAgent429ErrorStartAgent(
            agent429ErrorStartAgentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(StartAgentError)} holds no value.");
    }

    private static Task<StartAgentError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<Agent402ErrorStartAgent>().As(AsAgent402ErrorStartAgent),
            429 => response.Json<Agent429ErrorStartAgent>().As(AsAgent429ErrorStartAgent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StartAgentError> Response { get; } = new(Create);
}
