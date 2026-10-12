using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetHistoricalCreditUsageError : ApiError
{
    private readonly Optional<TeamCreditUsageHistorical500Error1> _teamCreditUsageHistorical500Error1Value;

    private GetHistoricalCreditUsageError(Optional<TeamCreditUsageHistorical500Error1> teamCreditUsageHistorical500Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _teamCreditUsageHistorical500Error1Value = teamCreditUsageHistorical500Error1Value;
    }

    private static GetHistoricalCreditUsageError AsTeamCreditUsageHistorical500Error1(TeamCreditUsageHistorical500Error1 value) =>
        new(Optional<TeamCreditUsageHistorical500Error1>.Some(value), default);

    private static GetHistoricalCreditUsageError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetTeamCreditUsageHistorical500Error1(out TeamCreditUsageHistorical500Error1 value) =>
        _teamCreditUsageHistorical500Error1Value.TryGetValue(out value);

    private static Task<GetHistoricalCreditUsageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.Json<TeamCreditUsageHistorical500Error1>().As(AsTeamCreditUsageHistorical500Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetHistoricalCreditUsageError> Response { get; } = new(Create);
}
