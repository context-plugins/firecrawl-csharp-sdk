using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAgentResponse>))]
public sealed class StatusAgentResponse : OpenStringEnum<StatusAgentResponse>
{
    private StatusAgentResponse(string value) : base(value)
    {
    }

    public static readonly StatusAgentResponse Processing = new("processing");

    public static readonly StatusAgentResponse Completed = new("completed");

    public static readonly StatusAgentResponse Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onProcessing,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Processing => onProcessing(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onProcessing, Action onCompleted, Action onFailed, Action<string> otherwise)
    {
        if (this == Processing) onProcessing();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
