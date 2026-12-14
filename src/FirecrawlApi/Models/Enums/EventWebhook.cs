using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventWebhook>))]
public sealed class EventWebhook : OpenStringEnum<EventWebhook>
{
    private EventWebhook(string value) : base(value)
    {
    }

    public static readonly EventWebhook Completed = new("completed");

    public static readonly EventWebhook Page = new("page");

    public static readonly EventWebhook Failed = new("failed");

    public static readonly EventWebhook Started = new("started");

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
