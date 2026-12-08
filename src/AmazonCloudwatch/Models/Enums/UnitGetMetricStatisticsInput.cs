using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The unit for a given metric. If you omit Unit, all data that was collected with any unit is returned, along with the corresponding units that were specified when the data was reported to CloudWatch. If you specify a unit, the operation returns only data that was collected with that unit specified. If you specify a unit that does not match the data collected, the results of the operation are null. CloudWatch does not perform unit conversions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UnitGetMetricStatisticsInput>))]
public sealed class UnitGetMetricStatisticsInput : OpenStringEnum<UnitGetMetricStatisticsInput>
{
    private UnitGetMetricStatisticsInput(string value) : base(value)
    {
    }

    public static readonly UnitGetMetricStatisticsInput Seconds = new("Seconds");

    public static readonly UnitGetMetricStatisticsInput Microseconds = new("Microseconds");

    public static readonly UnitGetMetricStatisticsInput Milliseconds = new("Milliseconds");

    public static readonly UnitGetMetricStatisticsInput Bytes = new("Bytes");

    public static readonly UnitGetMetricStatisticsInput Kilobytes = new("Kilobytes");

    public static readonly UnitGetMetricStatisticsInput Megabytes = new("Megabytes");

    public static readonly UnitGetMetricStatisticsInput Gigabytes = new("Gigabytes");

    public static readonly UnitGetMetricStatisticsInput Terabytes = new("Terabytes");

    public static readonly UnitGetMetricStatisticsInput Bits = new("Bits");

    public static readonly UnitGetMetricStatisticsInput Kilobits = new("Kilobits");

    public static readonly UnitGetMetricStatisticsInput Megabits = new("Megabits");

    public static readonly UnitGetMetricStatisticsInput Gigabits = new("Gigabits");

    public static readonly UnitGetMetricStatisticsInput Terabits = new("Terabits");

    public static readonly UnitGetMetricStatisticsInput Percent = new("Percent");

    public static readonly UnitGetMetricStatisticsInput Count = new("Count");

    public static readonly UnitGetMetricStatisticsInput BytesSecond = new("Bytes/Second");

    public static readonly UnitGetMetricStatisticsInput KilobytesSecond = new("Kilobytes/Second");

    public static readonly UnitGetMetricStatisticsInput MegabytesSecond = new("Megabytes/Second");

    public static readonly UnitGetMetricStatisticsInput GigabytesSecond = new("Gigabytes/Second");

    public static readonly UnitGetMetricStatisticsInput TerabytesSecond = new("Terabytes/Second");

    public static readonly UnitGetMetricStatisticsInput BitsSecond = new("Bits/Second");

    public static readonly UnitGetMetricStatisticsInput KilobitsSecond = new("Kilobits/Second");

    public static readonly UnitGetMetricStatisticsInput MegabitsSecond = new("Megabits/Second");

    public static readonly UnitGetMetricStatisticsInput GigabitsSecond = new("Gigabits/Second");

    public static readonly UnitGetMetricStatisticsInput TerabitsSecond = new("Terabits/Second");

    public static readonly UnitGetMetricStatisticsInput CountSecond = new("Count/Second");

    public static readonly UnitGetMetricStatisticsInput None = new("None");

    public TResult Match<TResult>(Func<TResult> onSeconds,
        Func<TResult> onMicroseconds,
        Func<TResult> onMilliseconds,
        Func<TResult> onBytes,
        Func<TResult> onKilobytes,
        Func<TResult> onMegabytes,
        Func<TResult> onGigabytes,
        Func<TResult> onTerabytes,
        Func<TResult> onBits,
        Func<TResult> onKilobits,
        Func<TResult> onMegabits,
        Func<TResult> onGigabits,
        Func<TResult> onTerabits,
        Func<TResult> onPercent,
        Func<TResult> onCount,
        Func<TResult> onBytesSecond,
        Func<TResult> onKilobytesSecond,
        Func<TResult> onMegabytesSecond,
        Func<TResult> onGigabytesSecond,
        Func<TResult> onTerabytesSecond,
        Func<TResult> onBitsSecond,
        Func<TResult> onKilobitsSecond,
        Func<TResult> onMegabitsSecond,
        Func<TResult> onGigabitsSecond,
        Func<TResult> onTerabitsSecond,
        Func<TResult> onCountSecond,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Seconds => onSeconds(),
            _ when this == Microseconds => onMicroseconds(),
            _ when this == Milliseconds => onMilliseconds(),
            _ when this == Bytes => onBytes(),
            _ when this == Kilobytes => onKilobytes(),
            _ when this == Megabytes => onMegabytes(),
            _ when this == Gigabytes => onGigabytes(),
            _ when this == Terabytes => onTerabytes(),
            _ when this == Bits => onBits(),
            _ when this == Kilobits => onKilobits(),
            _ when this == Megabits => onMegabits(),
            _ when this == Gigabits => onGigabits(),
            _ when this == Terabits => onTerabits(),
            _ when this == Percent => onPercent(),
            _ when this == Count => onCount(),
            _ when this == BytesSecond => onBytesSecond(),
            _ when this == KilobytesSecond => onKilobytesSecond(),
            _ when this == MegabytesSecond => onMegabytesSecond(),
            _ when this == GigabytesSecond => onGigabytesSecond(),
            _ when this == TerabytesSecond => onTerabytesSecond(),
            _ when this == BitsSecond => onBitsSecond(),
            _ when this == KilobitsSecond => onKilobitsSecond(),
            _ when this == MegabitsSecond => onMegabitsSecond(),
            _ when this == GigabitsSecond => onGigabitsSecond(),
            _ when this == TerabitsSecond => onTerabitsSecond(),
            _ when this == CountSecond => onCountSecond(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onSeconds,
        Action onMicroseconds,
        Action onMilliseconds,
        Action onBytes,
        Action onKilobytes,
        Action onMegabytes,
        Action onGigabytes,
        Action onTerabytes,
        Action onBits,
        Action onKilobits,
        Action onMegabits,
        Action onGigabits,
        Action onTerabits,
        Action onPercent,
        Action onCount,
        Action onBytesSecond,
        Action onKilobytesSecond,
        Action onMegabytesSecond,
        Action onGigabytesSecond,
        Action onTerabytesSecond,
        Action onBitsSecond,
        Action onKilobitsSecond,
        Action onMegabitsSecond,
        Action onGigabitsSecond,
        Action onTerabitsSecond,
        Action onCountSecond,
        Action onNone,
        Action<string> otherwise)
    {
        if (this == Seconds) onSeconds();
        else if (this == Microseconds) onMicroseconds();
        else if (this == Milliseconds) onMilliseconds();
        else if (this == Bytes) onBytes();
        else if (this == Kilobytes) onKilobytes();
        else if (this == Megabytes) onMegabytes();
        else if (this == Gigabytes) onGigabytes();
        else if (this == Terabytes) onTerabytes();
        else if (this == Bits) onBits();
        else if (this == Kilobits) onKilobits();
        else if (this == Megabits) onMegabits();
        else if (this == Gigabits) onGigabits();
        else if (this == Terabits) onTerabits();
        else if (this == Percent) onPercent();
        else if (this == Count) onCount();
        else if (this == BytesSecond) onBytesSecond();
        else if (this == KilobytesSecond) onKilobytesSecond();
        else if (this == MegabytesSecond) onMegabytesSecond();
        else if (this == GigabytesSecond) onGigabytesSecond();
        else if (this == TerabytesSecond) onTerabytesSecond();
        else if (this == BitsSecond) onBitsSecond();
        else if (this == KilobitsSecond) onKilobitsSecond();
        else if (this == MegabitsSecond) onMegabitsSecond();
        else if (this == GigabitsSecond) onGigabitsSecond();
        else if (this == TerabitsSecond) onTerabitsSecond();
        else if (this == CountSecond) onCountSecond();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
