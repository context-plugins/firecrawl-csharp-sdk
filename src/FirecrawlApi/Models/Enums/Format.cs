using System;
using System.Text.Json.Serialization;
using FirecrawlApi.Core.Enum;

namespace FirecrawlApi.Models.Enums;

/// <summary>
/// The page size of the resulting PDF
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Format>))]
public sealed record Format : OpenStringEnum<Format>
{
    private Format(string value) : base(value)
    {
    }

    public static readonly Format A0 = new("A0");

    public static readonly Format A1 = new("A1");

    public static readonly Format A2 = new("A2");

    public static readonly Format A3 = new("A3");

    public static readonly Format A4 = new("A4");

    public static readonly Format A5 = new("A5");

    public static readonly Format A6 = new("A6");

    public static readonly Format Letter = new("Letter");

    public static readonly Format Legal = new("Legal");

    public static readonly Format Tabloid = new("Tabloid");

    public static readonly Format Ledger = new("Ledger");

    public TResult Match<TResult>(Func<TResult> onA0,
        Func<TResult> onA1,
        Func<TResult> onA2,
        Func<TResult> onA3,
        Func<TResult> onA4,
        Func<TResult> onA5,
        Func<TResult> onA6,
        Func<TResult> onLetter,
        Func<TResult> onLegal,
        Func<TResult> onTabloid,
        Func<TResult> onLedger,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == A0 => onA0(),
            _ when this == A1 => onA1(),
            _ when this == A2 => onA2(),
            _ when this == A3 => onA3(),
            _ when this == A4 => onA4(),
            _ when this == A5 => onA5(),
            _ when this == A6 => onA6(),
            _ when this == Letter => onLetter(),
            _ when this == Legal => onLegal(),
            _ when this == Tabloid => onTabloid(),
            _ when this == Ledger => onLedger(),
            _ => otherwise(Value)
        };

    public void Match(Action onA0,
        Action onA1,
        Action onA2,
        Action onA3,
        Action onA4,
        Action onA5,
        Action onA6,
        Action onLetter,
        Action onLegal,
        Action onTabloid,
        Action onLedger,
        Action<string> otherwise)
    {
        if (this == A0) onA0();
        else if (this == A1) onA1();
        else if (this == A2) onA2();
        else if (this == A3) onA3();
        else if (this == A4) onA4();
        else if (this == A5) onA5();
        else if (this == A6) onA6();
        else if (this == Letter) onLetter();
        else if (this == Legal) onLegal();
        else if (this == Tabloid) onTabloid();
        else if (this == Ledger) onLedger();
        else otherwise(Value);
    }
}
