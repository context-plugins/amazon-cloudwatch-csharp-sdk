using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies the rolling interval unit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DurationUnitRollingInterval>))]
public sealed class DurationUnitRollingInterval : OpenStringEnum<DurationUnitRollingInterval>
{
    private DurationUnitRollingInterval(string value) : base(value)
    {
    }

    public static readonly DurationUnitRollingInterval Minute = new("MINUTE");

    public static readonly DurationUnitRollingInterval Hour = new("HOUR");

    public static readonly DurationUnitRollingInterval Day = new("DAY");

    public static readonly DurationUnitRollingInterval Month = new("MONTH");

    public TResult Match<TResult>(Func<TResult> onMinute,
        Func<TResult> onHour,
        Func<TResult> onDay,
        Func<TResult> onMonth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Minute => onMinute(),
            _ when this == Hour => onHour(),
            _ when this == Day => onDay(),
            _ when this == Month => onMonth(),
            _ => otherwise(Value)
        };

    public void Match(Action onMinute, Action onHour, Action onDay, Action onMonth, Action<string> otherwise)
    {
        if (this == Minute) onMinute();
        else if (this == Hour) onHour();
        else if (this == Day) onDay();
        else if (this == Month) onMonth();
        else otherwise(Value);
    }
}
