using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The unit of time for the exclusion window duration. Valid values: MINUTE, HOUR, DAY, MONTH.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DurationUnitWindow>))]
public sealed class DurationUnitWindow : OpenStringEnum<DurationUnitWindow>
{
    private DurationUnitWindow(string value) : base(value)
    {
    }

    public static readonly DurationUnitWindow Minute = new("MINUTE");

    public static readonly DurationUnitWindow Hour = new("HOUR");

    public static readonly DurationUnitWindow Day = new("DAY");

    public static readonly DurationUnitWindow Month = new("MONTH");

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
