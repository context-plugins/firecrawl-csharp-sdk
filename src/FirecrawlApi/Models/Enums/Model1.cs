using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Model preset used for the agent run
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Model1>))]
public sealed record Model1 : OpenStringEnum<Model1>
{
    private Model1(string value) : base(value)
    {
    }

    public static readonly Model1 Spark1Pro = new("spark-1-pro");

    public static readonly Model1 Spark1Mini = new("spark-1-mini");

    public TResult Match<TResult>(Func<TResult> onSpark1Pro,
        Func<TResult> onSpark1Mini,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spark1Pro => onSpark1Pro(),
            _ when this == Spark1Mini => onSpark1Mini(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpark1Pro, Action onSpark1Mini, Action<string> otherwise)
    {
        if (this == Spark1Pro) onSpark1Pro();
        else if (this == Spark1Mini) onSpark1Mini();
        else otherwise(Value);
    }
}
