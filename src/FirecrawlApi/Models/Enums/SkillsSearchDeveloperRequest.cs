using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Set to <c>only</c> to limit the search to indexed agent-skill files.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SkillsSearchDeveloperRequest>))]
public sealed class SkillsSearchDeveloperRequest : OpenStringEnum<SkillsSearchDeveloperRequest>
{
    private SkillsSearchDeveloperRequest(string value) : base(value)
    {
    }

    public static readonly SkillsSearchDeveloperRequest Only = new("only");

    public TResult Match<TResult>(Func<TResult> onOnly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Only => onOnly(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnly, Action<string> otherwise)
    {
        if (this == Only) onOnly();
        else otherwise(Value);
    }
}
