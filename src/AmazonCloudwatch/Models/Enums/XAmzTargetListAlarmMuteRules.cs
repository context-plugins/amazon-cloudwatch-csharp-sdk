using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAlarmMuteRules>))]
public sealed class XAmzTargetListAlarmMuteRules : OpenStringEnum<XAmzTargetListAlarmMuteRules>
{
    private XAmzTargetListAlarmMuteRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAlarmMuteRules GraniteServiceVersion20100801ListAlarmMuteRules = new(
        "GraniteServiceVersion20100801.ListAlarmMuteRules");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801ListAlarmMuteRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801ListAlarmMuteRules => onGraniteServiceVersion20100801ListAlarmMuteRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801ListAlarmMuteRules, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801ListAlarmMuteRules) onGraniteServiceVersion20100801ListAlarmMuteRules();
        else otherwise(Value);
    }
}
