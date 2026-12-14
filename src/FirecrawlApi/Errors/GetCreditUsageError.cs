using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetCreditUsageError : ApiError
{
    private readonly Optional<TeamCreditUsage404ErrorGetCreditUsage> _teamCreditUsage404ErrorGetCreditUsageValue;

    private readonly Optional<TeamCreditUsage500ErrorGetCreditUsage> _teamCreditUsage500ErrorGetCreditUsageValue;

    private GetCreditUsageError(Optional<TeamCreditUsage404ErrorGetCreditUsage> teamCreditUsage404ErrorGetCreditUsageValue,
        Optional<TeamCreditUsage500ErrorGetCreditUsage> teamCreditUsage500ErrorGetCreditUsageValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _teamCreditUsage404ErrorGetCreditUsageValue = teamCreditUsage404ErrorGetCreditUsageValue;
        _teamCreditUsage500ErrorGetCreditUsageValue = teamCreditUsage500ErrorGetCreditUsageValue;
    }

    private static GetCreditUsageError AsTeamCreditUsage404ErrorGetCreditUsage(TeamCreditUsage404ErrorGetCreditUsage value) =>
        new(Optional<TeamCreditUsage404ErrorGetCreditUsage>.Some(value), default, default);

    private static GetCreditUsageError AsTeamCreditUsage500ErrorGetCreditUsage(TeamCreditUsage500ErrorGetCreditUsage value) =>
        new(default, Optional<TeamCreditUsage500ErrorGetCreditUsage>.Some(value), default);

    private static GetCreditUsageError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetTeamCreditUsage404ErrorGetCreditUsage([NotNullWhen(true)] out TeamCreditUsage404ErrorGetCreditUsage? value) =>
        _teamCreditUsage404ErrorGetCreditUsageValue.TryGetValue(out value);

    public bool TryGetTeamCreditUsage500ErrorGetCreditUsage([NotNullWhen(true)] out TeamCreditUsage500ErrorGetCreditUsage? value) =>
        _teamCreditUsage500ErrorGetCreditUsageValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<TeamCreditUsage404ErrorGetCreditUsage, TResult> onTeamCreditUsage404ErrorGetCreditUsage,
        Func<TeamCreditUsage500ErrorGetCreditUsage, TResult> onTeamCreditUsage500ErrorGetCreditUsage,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetTeamCreditUsage404ErrorGetCreditUsage(
                out var teamCreditUsage404ErrorGetCreditUsageValue) => onTeamCreditUsage404ErrorGetCreditUsage(
                teamCreditUsage404ErrorGetCreditUsageValue),
            _ when TryGetTeamCreditUsage500ErrorGetCreditUsage(
                out var teamCreditUsage500ErrorGetCreditUsageValue) => onTeamCreditUsage500ErrorGetCreditUsage(
                teamCreditUsage500ErrorGetCreditUsageValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCreditUsageError)} holds no value.")
        };

    public void Match(Action<TeamCreditUsage404ErrorGetCreditUsage> onTeamCreditUsage404ErrorGetCreditUsage,
        Action<TeamCreditUsage500ErrorGetCreditUsage> onTeamCreditUsage500ErrorGetCreditUsage,
        Action<RawError> otherwise)
    {
        if (TryGetTeamCreditUsage404ErrorGetCreditUsage(
            out var teamCreditUsage404ErrorGetCreditUsageValue)) onTeamCreditUsage404ErrorGetCreditUsage(
            teamCreditUsage404ErrorGetCreditUsageValue);
        else if (TryGetTeamCreditUsage500ErrorGetCreditUsage(
            out var teamCreditUsage500ErrorGetCreditUsageValue)) onTeamCreditUsage500ErrorGetCreditUsage(
            teamCreditUsage500ErrorGetCreditUsageValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCreditUsageError)} holds no value.");
    }

    private static Task<GetCreditUsageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<TeamCreditUsage404ErrorGetCreditUsage>().As(AsTeamCreditUsage404ErrorGetCreditUsage),
            500 => response.Json<TeamCreditUsage500ErrorGetCreditUsage>().As(AsTeamCreditUsage500ErrorGetCreditUsage),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCreditUsageError> Response { get; } = new(Create);
}
