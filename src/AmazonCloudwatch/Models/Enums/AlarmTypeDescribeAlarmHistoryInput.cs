using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AlarmTypeDescribeAlarmHistoryInput>))]
public sealed class AlarmTypeDescribeAlarmHistoryInput : OpenStringEnum<AlarmTypeDescribeAlarmHistoryInput>
{
    private AlarmTypeDescribeAlarmHistoryInput(string value) : base(value)
    {
    }

    public static readonly AlarmTypeDescribeAlarmHistoryInput CompositeAlarm = new("CompositeAlarm");

    public static readonly AlarmTypeDescribeAlarmHistoryInput MetricAlarm = new("MetricAlarm");

    public static readonly AlarmTypeDescribeAlarmHistoryInput LogAlarm = new("LogAlarm");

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
