using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed record Event : OpenStringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event MonitorPage = new("monitor.page");

    public static readonly Event MonitorCheckCompleted = new("monitor.check.completed");

    public TResult Match<TResult>(Func<TResult> onMonitorPage,
        Func<TResult> onMonitorCheckCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MonitorPage => onMonitorPage(),
            _ when this == MonitorCheckCompleted => onMonitorCheckCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onMonitorPage, Action onMonitorCheckCompleted, Action<string> otherwise)
    {
        if (this == MonitorPage) onMonitorPage();
        else if (this == MonitorCheckCompleted) onMonitorCheckCompleted();
        else otherwise(Value);
    }
}
