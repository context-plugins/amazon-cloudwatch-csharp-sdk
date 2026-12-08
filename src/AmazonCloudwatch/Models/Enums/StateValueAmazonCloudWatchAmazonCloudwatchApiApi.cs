using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The value of the state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateValueAmazonCloudWatchAmazonCloudwatchApiApi>))]
public sealed class StateValueAmazonCloudWatchAmazonCloudwatchApiApi : OpenStringEnum<StateValueAmazonCloudWatchAmazonCloudwatchApiApi>
{
    private StateValueAmazonCloudWatchAmazonCloudwatchApiApi(string value) : base(value)
    {
    }

    public static readonly StateValueAmazonCloudWatchAmazonCloudwatchApiApi Ok = new("OK");

    public static readonly StateValueAmazonCloudWatchAmazonCloudwatchApiApi Alarm = new("ALARM");

    public static readonly StateValueAmazonCloudWatchAmazonCloudwatchApiApi InsufficientData = new("INSUFFICIENT_DATA");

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
