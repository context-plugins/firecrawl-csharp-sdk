using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed record Event : StringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event Completed = new("completed");

    public static readonly Event Page = new("page");

    public static readonly Event Failed = new("failed");

    public static readonly Event Started = new("started");

    public static Event FromValue(string value) => FromValueCore(value);
}
