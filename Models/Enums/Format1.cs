using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Format1>))]
public sealed record Format1 : StringEnum<Format1>
{
    private Format1(string value) : base(value)
    {
    }

    public static readonly Format1 Markdown = new("markdown");

    public static readonly Format1 Json = new("json");

    public static readonly Format1 Branding = new("branding");

    public static Format1 FromValue(string value) => FromValueCore(value);
}
