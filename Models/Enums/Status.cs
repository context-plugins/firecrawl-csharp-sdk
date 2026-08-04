using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// The current status of the extract job
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed record Status : StringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Completed = new("completed");

    public static readonly Status Processing = new("processing");

    public static readonly Status Failed = new("failed");

    public static readonly Status Cancelled = new("cancelled");

    public static Status FromValue(string value) => FromValueCore(value);
}
