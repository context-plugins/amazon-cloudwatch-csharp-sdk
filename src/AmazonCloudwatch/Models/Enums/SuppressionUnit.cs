using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies whether the value of value is in seconds, minutes, or hours.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SuppressionUnit>))]
public sealed class SuppressionUnit : OpenStringEnum<SuppressionUnit>
{
    private SuppressionUnit(string value) : base(value)
    {
    }

    public static readonly SuppressionUnit Seconds = new("SECONDS");

    public static readonly SuppressionUnit Minutes = new("MINUTES");

    public static readonly SuppressionUnit Hours = new("HOURS");

    public TResult Match<TResult>(Func<TResult> onSeconds,
        Func<TResult> onMinutes,
        Func<TResult> onHours,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Seconds => onSeconds(),
            _ when this == Minutes => onMinutes(),
            _ when this == Hours => onHours(),
            _ => otherwise(Value)
        };

    public void Match(Action onSeconds, Action onMinutes, Action onHours, Action<string> otherwise)
    {
        if (this == Seconds) onSeconds();
        else if (this == Minutes) onMinutes();
        else if (this == Hours) onHours();
        else otherwise(Value);
    }
}
