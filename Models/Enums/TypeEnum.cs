using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : StringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Added = new("added");

    public static readonly TypeEnum Removed = new("removed");

    public static readonly TypeEnum Changed = new("changed");

    public static TypeEnum FromValue(string value) => FromValueCore(value);
}
