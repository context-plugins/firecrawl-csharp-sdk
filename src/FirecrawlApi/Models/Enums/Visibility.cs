using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// The visibility of the current page/URL. 'visible' means the URL was discovered through an organic route (links or sitemap), 'hidden' means the URL was discovered through memory from previous crawls.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Visibility>))]
public sealed record Visibility : OpenStringEnum<Visibility>
{
    private Visibility(string value) : base(value)
    {
    }

    public static readonly Visibility Visible = new("visible");

    public static readonly Visibility Hidden = new("hidden");

    public TResult Match<TResult>(Func<TResult> onVisible, Func<TResult> onHidden, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Visible => onVisible(),
            _ when this == Hidden => onHidden(),
            _ => otherwise(Value)
        };

    public void Match(Action onVisible, Action onHidden, Action<string> otherwise)
    {
        if (this == Visible) onVisible();
        else if (this == Hidden) onHidden();
        else otherwise(Value);
    }
}
