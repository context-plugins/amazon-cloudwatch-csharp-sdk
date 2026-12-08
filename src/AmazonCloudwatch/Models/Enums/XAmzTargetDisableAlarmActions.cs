using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableAlarmActions>))]
public sealed class XAmzTargetDisableAlarmActions : OpenStringEnum<XAmzTargetDisableAlarmActions>
{
    private XAmzTargetDisableAlarmActions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableAlarmActions GraniteServiceVersion20100801DisableAlarmActions = new(
        "GraniteServiceVersion20100801.DisableAlarmActions");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DisableAlarmActions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DisableAlarmActions => onGraniteServiceVersion20100801DisableAlarmActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DisableAlarmActions, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DisableAlarmActions) onGraniteServiceVersion20100801DisableAlarmActions();
        else otherwise(Value);
    }
}
