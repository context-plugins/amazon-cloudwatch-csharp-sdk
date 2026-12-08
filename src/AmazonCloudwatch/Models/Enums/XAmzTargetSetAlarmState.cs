using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetAlarmState>))]
public sealed class XAmzTargetSetAlarmState : OpenStringEnum<XAmzTargetSetAlarmState>
{
    private XAmzTargetSetAlarmState(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetAlarmState GraniteServiceVersion20100801SetAlarmState = new(
        "GraniteServiceVersion20100801.SetAlarmState");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801SetAlarmState,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801SetAlarmState => onGraniteServiceVersion20100801SetAlarmState(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801SetAlarmState, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801SetAlarmState) onGraniteServiceVersion20100801SetAlarmState();
        else otherwise(Value);
    }
}
