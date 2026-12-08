using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specify this parameter to receive information only about alarms that are currently in the state that you specify.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateValueDescribeAlarmsInput>))]
public sealed class StateValueDescribeAlarmsInput : OpenStringEnum<StateValueDescribeAlarmsInput>
{
    private StateValueDescribeAlarmsInput(string value) : base(value)
    {
    }

    public static readonly StateValueDescribeAlarmsInput Ok = new("OK");

    public static readonly StateValueDescribeAlarmsInput Alarm = new("ALARM");

    public static readonly StateValueDescribeAlarmsInput InsufficientData = new("INSUFFICIENT_DATA");

    public TResult Match<TResult>(Func<TResult> onOk,
        Func<TResult> onAlarm,
        Func<TResult> onInsufficientData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ok => onOk(),
            _ when this == Alarm => onAlarm(),
            _ when this == InsufficientData => onInsufficientData(),
            _ => otherwise(Value)
        };

    public void Match(Action onOk, Action onAlarm, Action onInsufficientData, Action<string> otherwise)
    {
        if (this == Ok) onOk();
        else if (this == Alarm) onAlarm();
        else if (this == InsufficientData) onInsufficientData();
        else otherwise(Value);
    }
}
