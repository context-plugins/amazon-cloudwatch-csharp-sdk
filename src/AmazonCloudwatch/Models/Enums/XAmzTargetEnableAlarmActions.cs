using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableAlarmActions>))]
public sealed class XAmzTargetEnableAlarmActions : OpenStringEnum<XAmzTargetEnableAlarmActions>
{
    private XAmzTargetEnableAlarmActions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableAlarmActions GraniteServiceVersion20100801EnableAlarmActions = new(
        "GraniteServiceVersion20100801.EnableAlarmActions");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801EnableAlarmActions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801EnableAlarmActions => onGraniteServiceVersion20100801EnableAlarmActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801EnableAlarmActions, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801EnableAlarmActions) onGraniteServiceVersion20100801EnableAlarmActions();
        else otherwise(Value);
    }
}
