using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Result kind.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1>))]
public sealed record Type1 : StringEnum<Type1>
{
    private Type1(string value) : base(value)
    {
    }

    public static readonly Type1 Doc = new("doc");

    public static readonly Type1 Issue = new("issue");

    public static readonly Type1 PullRequest = new("pull_request");

    public static readonly Type1 Readme = new("readme");

    public static Type1 FromValue(string value) => FromValueCore(value);
}
