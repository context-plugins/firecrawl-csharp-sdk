using System.Text.Json.Serialization;
using Firecrawl.Core.Enum;

namespace Firecrawl.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Skills>))]
public sealed record Skills : StringEnum<Skills>
{
    private Skills(string value) : base(value)
    {
    }

    public static readonly Skills Only = new("only");

    public static Skills FromValue(string value) => FromValueCore(value);
}
