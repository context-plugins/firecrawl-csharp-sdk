using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetHistoricalCreditUsageError : ApiError
{
    private readonly Optional<TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage> _teamCreditUsageHistorical500ErrorGetHistoricalCreditUsageValue;

    private GetHistoricalCreditUsageError(Optional<TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage> teamCreditUsageHistorical500ErrorGetHistoricalCreditUsageValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _teamCreditUsageHistorical500ErrorGetHistoricalCreditUsageValue =
            teamCreditUsageHistorical500ErrorGetHistoricalCreditUsageValue;
    }

    private static GetHistoricalCreditUsageError AsTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage(TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage value) =>
        new(Optional<TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage>.Some(value), default);

    private static GetHistoricalCreditUsageError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage([NotNullWhen(true)] out TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage? value) =>
        _teamCreditUsageHistorical500ErrorGetHistoricalCreditUsageValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage, TResult> onTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage(
                out var teamCreditUsageHistorical500ErrorGetHistoricalCreditUsageValue) => onTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage(
                teamCreditUsageHistorical500ErrorGetHistoricalCreditUsageValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetHistoricalCreditUsageError)} holds no value.")
        };

    public void Match(Action<TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage> onTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage,
        Action<RawError> otherwise)
    {
        if (TryGetTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage(
            out var teamCreditUsageHistorical500ErrorGetHistoricalCreditUsageValue)) onTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage(
            teamCreditUsageHistorical500ErrorGetHistoricalCreditUsageValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetHistoricalCreditUsageError)} holds no value.");
    }

    private static Task<GetHistoricalCreditUsageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.Json<TeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage>().As(
                AsTeamCreditUsageHistorical500ErrorGetHistoricalCreditUsage),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetHistoricalCreditUsageError> Response { get; } = new(Create);
}
