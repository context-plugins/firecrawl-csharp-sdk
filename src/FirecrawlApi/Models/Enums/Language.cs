using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Language of the code to execute. Use <c>node</c> for JavaScript or <c>bash</c> for agent-browser CLI commands.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Language>))]
public sealed record Language : OpenStringEnum<Language>
{
    private Language(string value) : base(value)
    {
    }

    public static readonly Language Python = new("python");

    public static readonly Language Node = new("node");

    public static readonly Language Bash = new("bash");

    public TResult Match<TResult>(Func<TResult> onPython,
        Func<TResult> onNode,
        Func<TResult> onBash,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Python => onPython(),
            _ when this == Node => onNode(),
            _ when this == Bash => onBash(),
            _ => otherwise(Value)
        };

    public void Match(Action onPython, Action onNode, Action onBash, Action<string> otherwise)
    {
        if (this == Python) onPython();
        else if (this == Node) onNode();
        else if (this == Bash) onBash();
        else otherwise(Value);
    }
}
