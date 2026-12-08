using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusListAlarmMuteRulesInput>))]
public sealed class StatusListAlarmMuteRulesInput : OpenStringEnum<StatusListAlarmMuteRulesInput>
{
    private StatusListAlarmMuteRulesInput(string value) : base(value)
    {
    }

    public static readonly StatusListAlarmMuteRulesInput Scheduled = new("SCHEDULED");

    public static readonly StatusListAlarmMuteRulesInput Active = new("ACTIVE");

    public static readonly StatusListAlarmMuteRulesInput Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled, Action onActive, Action onExpired, Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
