using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// When the value is ALARM, it means that the actions are suppressed because the suppressor alarm is in ALARM When the value is WaitPeriod, it means that the actions are suppressed because the composite alarm is waiting for the suppressor alarm to go into into the ALARM state. The maximum waiting time is as specified in ActionsSuppressorWaitPeriod. After this time, the composite alarm performs its actions. When the value is ExtensionPeriod, it means that the actions are suppressed because the composite alarm is waiting after the suppressor alarm went out of the ALARM state. The maximum waiting ti
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionsSuppressedBy>))]
public sealed class ActionsSuppressedBy : OpenStringEnum<ActionsSuppressedBy>
{
    private ActionsSuppressedBy(string value) : base(value)
    {
    }

    public static readonly ActionsSuppressedBy WaitPeriod = new("WaitPeriod");

    public static readonly ActionsSuppressedBy ExtensionPeriod = new("ExtensionPeriod");

    public static readonly ActionsSuppressedBy Alarm = new("Alarm");

    public TResult Match<TResult>(Func<TResult> onWaitPeriod,
        Func<TResult> onExtensionPeriod,
        Func<TResult> onAlarm,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WaitPeriod => onWaitPeriod(),
            _ when this == ExtensionPeriod => onExtensionPeriod(),
            _ when this == Alarm => onAlarm(),
            _ => otherwise(Value)
        };

    public void Match(Action onWaitPeriod, Action onExtensionPeriod, Action onAlarm, Action<string> otherwise)
    {
        if (this == WaitPeriod) onWaitPeriod();
        else if (this == ExtensionPeriod) onExtensionPeriod();
        else if (this == Alarm) onAlarm();
        else otherwise(Value);
    }
}
