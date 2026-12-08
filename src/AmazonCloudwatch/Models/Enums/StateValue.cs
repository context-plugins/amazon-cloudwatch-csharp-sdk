using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The state value for the alarm.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateValue>))]
public sealed class StateValue : OpenStringEnum<StateValue>
{
    private StateValue(string value) : base(value)
    {
    }

    public static readonly StateValue Ok = new("OK");

    public static readonly StateValue Alarm = new("ALARM");

    public static readonly StateValue InsufficientData = new("INSUFFICIENT_DATA");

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
