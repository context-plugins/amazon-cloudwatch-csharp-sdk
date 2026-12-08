using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of alarm, either metric alarm or composite alarm.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AlarmTypeAmazonCloudWatchAmazonCloudwatchApiApi>))]
public sealed class AlarmTypeAmazonCloudWatchAmazonCloudwatchApiApi : OpenStringEnum<AlarmTypeAmazonCloudWatchAmazonCloudwatchApiApi>
{
    private AlarmTypeAmazonCloudWatchAmazonCloudwatchApiApi(string value) : base(value)
    {
    }

    public static readonly AlarmTypeAmazonCloudWatchAmazonCloudwatchApiApi CompositeAlarm = new("CompositeAlarm");

    public static readonly AlarmTypeAmazonCloudWatchAmazonCloudwatchApiApi MetricAlarm = new("MetricAlarm");

    public static readonly AlarmTypeAmazonCloudWatchAmazonCloudwatchApiApi LogAlarm = new("LogAlarm");

    public TResult Match<TResult>(Func<TResult> onCompositeAlarm,
        Func<TResult> onMetricAlarm,
        Func<TResult> onLogAlarm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CompositeAlarm => onCompositeAlarm(),
            _ when this == MetricAlarm => onMetricAlarm(),
            _ when this == LogAlarm => onLogAlarm(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompositeAlarm, Action onMetricAlarm, Action onLogAlarm, Action<string> otherwise)
    {
        if (this == CompositeAlarm) onCompositeAlarm();
        else if (this == MetricAlarm) onMetricAlarm();
        else if (this == LogAlarm) onLogAlarm();
        else otherwise(Value);
    }
}
