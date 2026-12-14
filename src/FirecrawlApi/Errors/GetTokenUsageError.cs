using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetTokenUsageError : ApiError
{
    private readonly Optional<TeamTokenUsage404ErrorGetTokenUsage> _teamTokenUsage404ErrorGetTokenUsageValue;

    private readonly Optional<TeamTokenUsage500ErrorGetTokenUsage> _teamTokenUsage500ErrorGetTokenUsageValue;

    private GetTokenUsageError(Optional<TeamTokenUsage404ErrorGetTokenUsage> teamTokenUsage404ErrorGetTokenUsageValue,
        Optional<TeamTokenUsage500ErrorGetTokenUsage> teamTokenUsage500ErrorGetTokenUsageValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _teamTokenUsage404ErrorGetTokenUsageValue = teamTokenUsage404ErrorGetTokenUsageValue;
        _teamTokenUsage500ErrorGetTokenUsageValue = teamTokenUsage500ErrorGetTokenUsageValue;
    }

    private static GetTokenUsageError AsTeamTokenUsage404ErrorGetTokenUsage(TeamTokenUsage404ErrorGetTokenUsage value) =>
        new(Optional<TeamTokenUsage404ErrorGetTokenUsage>.Some(value), default, default);

    private static GetTokenUsageError AsTeamTokenUsage500ErrorGetTokenUsage(TeamTokenUsage500ErrorGetTokenUsage value) =>
        new(default, Optional<TeamTokenUsage500ErrorGetTokenUsage>.Some(value), default);

    private static GetTokenUsageError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetTeamTokenUsage404ErrorGetTokenUsage([NotNullWhen(true)] out TeamTokenUsage404ErrorGetTokenUsage? value) =>
        _teamTokenUsage404ErrorGetTokenUsageValue.TryGetValue(out value);

    public bool TryGetTeamTokenUsage500ErrorGetTokenUsage([NotNullWhen(true)] out TeamTokenUsage500ErrorGetTokenUsage? value) =>
        _teamTokenUsage500ErrorGetTokenUsageValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<TeamTokenUsage404ErrorGetTokenUsage, TResult> onTeamTokenUsage404ErrorGetTokenUsage,
        Func<TeamTokenUsage500ErrorGetTokenUsage, TResult> onTeamTokenUsage500ErrorGetTokenUsage,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTeamTokenUsage404ErrorGetTokenUsage(
                out var teamTokenUsage404ErrorGetTokenUsageValue) => onTeamTokenUsage404ErrorGetTokenUsage(
                teamTokenUsage404ErrorGetTokenUsageValue),
            _ when TryGetTeamTokenUsage500ErrorGetTokenUsage(
                out var teamTokenUsage500ErrorGetTokenUsageValue) => onTeamTokenUsage500ErrorGetTokenUsage(
                teamTokenUsage500ErrorGetTokenUsageValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetTokenUsageError)} holds no value.")
        };

    public void Match(Action<TeamTokenUsage404ErrorGetTokenUsage> onTeamTokenUsage404ErrorGetTokenUsage,
        Action<TeamTokenUsage500ErrorGetTokenUsage> onTeamTokenUsage500ErrorGetTokenUsage,
        Action<RawError> otherwise)
    {
        if (TryGetTeamTokenUsage404ErrorGetTokenUsage(
            out var teamTokenUsage404ErrorGetTokenUsageValue)) onTeamTokenUsage404ErrorGetTokenUsage(
            teamTokenUsage404ErrorGetTokenUsageValue);
        else if (TryGetTeamTokenUsage500ErrorGetTokenUsage(
            out var teamTokenUsage500ErrorGetTokenUsageValue)) onTeamTokenUsage500ErrorGetTokenUsage(
            teamTokenUsage500ErrorGetTokenUsageValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetTokenUsageError)} holds no value.");
    }

    private static Task<GetTokenUsageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<TeamTokenUsage404ErrorGetTokenUsage>().As(AsTeamTokenUsage404ErrorGetTokenUsage),
            500 => response.Json<TeamTokenUsage500ErrorGetTokenUsage>().As(AsTeamTokenUsage500ErrorGetTokenUsage),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetTokenUsageError> Response { get; } = new(Create);
}
