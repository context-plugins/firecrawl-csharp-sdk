using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status2>))]
public sealed record Status2 : StringEnum<Status2>
{
    private Status2(string value) : base(value)
    {
    }

    public static readonly Status2 Processing = new("processing");

    public static readonly Status2 Completed = new("completed");

    public static readonly Status2 Failed = new("failed");

    public static Status2 FromValue(string value) => FromValueCore(value);
}
