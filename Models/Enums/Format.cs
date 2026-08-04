using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed record Format : StringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format Markdown = new("markdown");

    public static readonly Format Html = new("html");

    public static readonly Format RawHtml = new("rawHtml");

    public static readonly Format Links = new("links");

    public static readonly Format Screenshot = new("screenshot");

    public static readonly Format ScreenshotFullPage = new("screenshot@fullPage");

    public static readonly Format Json = new("json");

    public static readonly Format ChangeTracking = new("changeTracking");

    public static readonly Format Branding = new("branding");

    public static Format FromValue(string value) => FromValueCore(value);
}
