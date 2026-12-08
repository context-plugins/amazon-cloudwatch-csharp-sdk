using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies the rolling interval unit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DurationUnit>))]
public sealed class DurationUnit : OpenStringEnum<DurationUnit>
{
    private DurationUnit(string value) : base(value)
    {
    }

    public static readonly DurationUnit Minute = new("MINUTE");

    public static readonly DurationUnit Hour = new("HOUR");

    public static readonly DurationUnit Day = new("DAY");

    public static readonly DurationUnit Month = new("MONTH");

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
