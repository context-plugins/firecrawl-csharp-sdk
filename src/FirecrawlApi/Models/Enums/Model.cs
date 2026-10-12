using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// The model to use for the agent task. spark-1-mini (default) is 60% cheaper, spark-1-pro offers higher accuracy for complex tasks
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Model>))]
public sealed record Model : OpenStringEnum<Model>
{
    private Model(string value) : base(value)
    {
    }

    public static readonly Model Spark1Mini = new("spark-1-mini");

    public static readonly Model Spark1Pro = new("spark-1-pro");

    public TResult Match<TResult>(Func<TResult> onSpark1Mini,
        Func<TResult> onSpark1Pro,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spark1Mini => onSpark1Mini(),
            _ when this == Spark1Pro => onSpark1Pro(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpark1Mini, Action onSpark1Pro, Action<string> otherwise)
    {
        if (this == Spark1Mini) onSpark1Mini();
        else if (this == Spark1Pro) onSpark1Pro();
        else otherwise(Value);
    }
}
