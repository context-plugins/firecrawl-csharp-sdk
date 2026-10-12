using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// Public PII entity buckets supported by Firecrawl redaction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RedactPiiEntity>))]
public sealed record RedactPiiEntity : OpenStringEnum<RedactPiiEntity>
{
    private RedactPiiEntity(string value) : base(value)
    {
    }

    public static readonly RedactPiiEntity Person = new("PERSON");

    public static readonly RedactPiiEntity Email = new("EMAIL");

    public static readonly RedactPiiEntity Phone = new("PHONE");

    public static readonly RedactPiiEntity Location = new("LOCATION");

    public static readonly RedactPiiEntity Financial = new("FINANCIAL");

    public static readonly RedactPiiEntity Secret = new("SECRET");

    public TResult Match<TResult>(Func<TResult> onPerson,
        Func<TResult> onEmail,
        Func<TResult> onPhone,
        Func<TResult> onLocation,
        Func<TResult> onFinancial,
        Func<TResult> onSecret,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Person => onPerson(),
            _ when this == Email => onEmail(),
            _ when this == Phone => onPhone(),
            _ when this == Location => onLocation(),
            _ when this == Financial => onFinancial(),
            _ when this == Secret => onSecret(),
            _ => otherwise(Value)
        };

    public void Match(Action onPerson,
        Action onEmail,
        Action onPhone,
        Action onLocation,
        Action onFinancial,
        Action onSecret,
        Action<string> otherwise)
    {
        if (this == Person) onPerson();
        else if (this == Email) onEmail();
        else if (this == Phone) onPhone();
        else if (this == Location) onLocation();
        else if (this == Financial) onFinancial();
        else if (this == Secret) onSecret();
        else otherwise(Value);
    }
}
