using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The severity level of this audit finding, indicating the importance and potential impact of the issue.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Severity>))]
public sealed class Severity : OpenStringEnum<Severity>
{
    private Severity(string value) : base(value)
    {
    }

    public static readonly Severity Critical = new("CRITICAL");

    public static readonly Severity High = new("HIGH");

    public static readonly Severity Medium = new("MEDIUM");

    public static readonly Severity Low = new("LOW");

    public static readonly Severity None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onCritical,
        Func<TResult> onHigh,
        Func<TResult> onMedium,
        Func<TResult> onLow,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Critical => onCritical(),
            _ when this == High => onHigh(),
            _ when this == Medium => onMedium(),
            _ when this == Low => onLow(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onCritical,
        Action onHigh,
        Action onMedium,
        Action onLow,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == Critical) onCritical();
        else if (this == High) onHigh();
        else if (this == Medium) onMedium();
        else if (this == Low) onLow();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
