using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Take a screenshot. The links will be in the response's <c>actions.screenshots</c> array.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1>))]
public sealed record Type1 : StringEnum<Type1>
{
    private Type1(string value) : base(value)
    {
    }

    public static readonly Type1 Screenshot = new("screenshot");

    public static Type1 FromValue(string value) => FromValueCore(value);
}
