using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Execute JavaScript code on the page
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeExecuteJavaScript>))]
public sealed class TypeExecuteJavaScript : OpenStringEnum<TypeExecuteJavaScript>
{
    private TypeExecuteJavaScript(string value) : base(value)
    {
    }

    public static readonly TypeExecuteJavaScript ExecuteJavascript = new("executeJavascript");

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
