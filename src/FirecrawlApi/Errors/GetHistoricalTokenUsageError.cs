using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetHistoricalTokenUsageError : ApiError
{
    private readonly Optional<TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage> _teamTokenUsageHistorical500ErrorGetHistoricalTokenUsageValue;

    private GetHistoricalTokenUsageError(Optional<TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage> teamTokenUsageHistorical500ErrorGetHistoricalTokenUsageValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _teamTokenUsageHistorical500ErrorGetHistoricalTokenUsageValue =
            teamTokenUsageHistorical500ErrorGetHistoricalTokenUsageValue;
    }

    private static GetHistoricalTokenUsageError AsTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage(TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage value) =>
        new(Optional<TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage>.Some(value), default);

    private static GetHistoricalTokenUsageError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage([NotNullWhen(true)] out TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage? value) =>
        _teamTokenUsageHistorical500ErrorGetHistoricalTokenUsageValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage, TResult> onTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage(
                out var teamTokenUsageHistorical500ErrorGetHistoricalTokenUsageValue) => onTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage(
                teamTokenUsageHistorical500ErrorGetHistoricalTokenUsageValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetHistoricalTokenUsageError)} holds no value.")
        };

    public void Match(Action<TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage> onTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage,
        Action<RawError> otherwise)
    {
        if (TryGetTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage(
            out var teamTokenUsageHistorical500ErrorGetHistoricalTokenUsageValue)) onTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage(
            teamTokenUsageHistorical500ErrorGetHistoricalTokenUsageValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetHistoricalTokenUsageError)} holds no value.");
    }

    private static Task<GetHistoricalTokenUsageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.Json<TeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage>().As(
                AsTeamTokenUsageHistorical500ErrorGetHistoricalTokenUsage),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetHistoricalTokenUsageError> Response { get; } = new(Create);
}
