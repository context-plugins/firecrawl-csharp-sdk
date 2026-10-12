using System.Threading.Tasks;
using FirecrawlApi.Core.ErrorResponse;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models;

namespace FirecrawlApi.Errors;

public sealed class GetHistoricalTokenUsageError : ApiError
{
    private readonly Optional<TeamTokenUsageHistorical500Error1> _teamTokenUsageHistorical500Error1Value;

    private GetHistoricalTokenUsageError(Optional<TeamTokenUsageHistorical500Error1> teamTokenUsageHistorical500Error1Value,
        Optional<RawError> fallback) : base(fallback)
    {
        _teamTokenUsageHistorical500Error1Value = teamTokenUsageHistorical500Error1Value;
    }

    private static GetHistoricalTokenUsageError AsTeamTokenUsageHistorical500Error1(TeamTokenUsageHistorical500Error1 value) =>
        new(Optional<TeamTokenUsageHistorical500Error1>.Some(value), default);

    private static GetHistoricalTokenUsageError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetTeamTokenUsageHistorical500Error1(out TeamTokenUsageHistorical500Error1 value) =>
        _teamTokenUsageHistorical500Error1Value.TryGetValue(out value);

    private static Task<GetHistoricalTokenUsageError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            500 => response.Json<TeamTokenUsageHistorical500Error1>().As(AsTeamTokenUsageHistorical500Error1),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetHistoricalTokenUsageError> Response { get; } = new(Create);
}
