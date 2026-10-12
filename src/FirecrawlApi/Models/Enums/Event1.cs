using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Event1>))]
public sealed record Event1 : OpenStringEnum<Event1>
{
    private Event1(string value) : base(value)
    {
    }

    public static readonly Event1 Completed = new("completed");

    public static readonly Event1 Page = new("page");

    public static readonly Event1 Failed = new("failed");

    public static readonly Event1 Started = new("started");

    public TResult Match<TResult>(Func<TResult> onCompleted,
        Func<TResult> onPage,
        Func<TResult> onFailed,
        Func<TResult> onStarted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Completed => onCompleted(),
            _ when this == Page => onPage(),
            _ when this == Failed => onFailed(),
            _ when this == Started => onStarted(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompleted, Action onPage, Action onFailed, Action onStarted, Action<string> otherwise)
    {
        if (this == Completed) onCompleted();
        else if (this == Page) onPage();
        else if (this == Failed) onFailed();
        else if (this == Started) onStarted();
        else otherwise(Value);
    }
}
