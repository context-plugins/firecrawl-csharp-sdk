using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Behavior when the classifier is unreachable: <c>closed</c> blocks (default), <c>open</c> allows.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailurePolicyVariantJahuaq>))]
public sealed class FailurePolicyVariantJahuaq : OpenStringEnum<FailurePolicyVariantJahuaq>
{
    private FailurePolicyVariantJahuaq(string value) : base(value)
    {
    }

    public static readonly FailurePolicyVariantJahuaq Open = new("open");

    public static readonly FailurePolicyVariantJahuaq Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onOpen, Func<TResult> onClosed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onClosed, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
