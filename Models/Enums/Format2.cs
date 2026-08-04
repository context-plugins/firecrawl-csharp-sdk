using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Format2>))]
public sealed record Format2 : StringEnum<Format2>
{
    private Format2(string value) : base(value)
    {
    }

    public static readonly Format2 Markdown = new("markdown");

    public static readonly Format2 Html = new("html");

    public static readonly Format2 RawHtml = new("rawHtml");

    public static readonly Format2 Links = new("links");

    public static readonly Format2 Screenshot = new("screenshot");

    public static readonly Format2 ScreenshotFullPage = new("screenshot@fullPage");

    public static readonly Format2 Json = new("json");

    public static readonly Format2 Branding = new("branding");

    public static Format2 FromValue(string value) => FromValueCore(value);
}
