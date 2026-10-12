using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Execute JavaScript code on the page
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type26>))]
public sealed record Type26 : OpenStringEnum<Type26>
{
    private Type26(string value) : base(value)
    {
    }

    public static readonly Type26 ExecuteJavascript = new("executeJavascript");

    public TResult Match<TResult>(Func<TResult> onExecuteJavascript, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ExecuteJavascript => onExecuteJavascript(),
            _ => otherwise(Value)
        };

    public void Match(Action onExecuteJavascript, Action<string> otherwise)
    {
        if (this == ExecuteJavascript) onExecuteJavascript();
        else otherwise(Value);
    }
}
