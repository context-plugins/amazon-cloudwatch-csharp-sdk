using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// A measure of the level of impact of the problem.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SeverityLevel>))]
public sealed class SeverityLevel : OpenStringEnum<SeverityLevel>
{
    private SeverityLevel(string value) : base(value)
    {
    }

    public static readonly SeverityLevel Informative = new("Informative");

    public static readonly SeverityLevel Low = new("Low");

    public static readonly SeverityLevel Medium = new("Medium");

    public static readonly SeverityLevel High = new("High");

    public TResult Match<TResult>(Func<TResult> onInformative,
        Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Informative => onInformative(),
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onInformative, Action onLow, Action onMedium, Action onHigh, Action<string> otherwise)
    {
        if (this == Informative) onInformative();
        else if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
