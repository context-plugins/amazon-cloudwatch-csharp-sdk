using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The statistic for the metric, other than percentiles. For percentile statistics, use ExtendedStatistics.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Statistic>))]
public sealed class Statistic : OpenStringEnum<Statistic>
{
    private Statistic(string value) : base(value)
    {
    }

    public static readonly Statistic SampleCount = new("SampleCount");

    public static readonly Statistic Average = new("Average");

    public static readonly Statistic Sum = new("Sum");

    public static readonly Statistic Minimum = new("Minimum");

    public static readonly Statistic Maximum = new("Maximum");

    public TResult Match<TResult>(Func<TResult> onSampleCount,
        Func<TResult> onAverage,
        Func<TResult> onSum,
        Func<TResult> onMinimum,
        Func<TResult> onMaximum,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SampleCount => onSampleCount(),
            _ when this == Average => onAverage(),
            _ when this == Sum => onSum(),
            _ when this == Minimum => onMinimum(),
            _ when this == Maximum => onMaximum(),
            _ => otherwise(Value)
        };

    public void Match(Action onSampleCount,
        Action onAverage,
        Action onSum,
        Action onMinimum,
        Action onMaximum,
        Action<string> otherwise)
    {
        if (this == SampleCount) onSampleCount();
        else if (this == Average) onAverage();
        else if (this == Sum) onSum();
        else if (this == Minimum) onMinimum();
        else if (this == Maximum) onMaximum();
        else otherwise(Value);
    }
}
