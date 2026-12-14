using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Models;
using FirecrawlApi.Models.Enums;

namespace FirecrawlApi.Models;

public record Web
{
    [JsonPropertyName("type")]
    public required TypeWeb Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time-based search parameter. Supports predefined time ranges (<c>qdr:h</c>, <c>qdr:d</c>, <c>qdr:w</c>, <c>qdr:m</c>, <c>qdr:y</c>), custom date ranges (<c>cdr:1,cd_min:MM/DD/YYYY,cd_max:MM/DD/YYYY</c>), and sort by date (<c>sbd:1</c>). Values can be combined, e.g. <c>sbd:1,qdr:w</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tbs")]
    public string? Tbs { get; init; }

    /// <summary>
    /// Location parameter for search results
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
