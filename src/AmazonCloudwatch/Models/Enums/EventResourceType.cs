using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The resource type that Application Insights attempted to configure, for example, CLOUDWATCH_ALARM.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventResourceType>))]
public sealed class EventResourceType : OpenStringEnum<EventResourceType>
{
    private EventResourceType(string value) : base(value)
    {
    }

    public static readonly EventResourceType CloudwatchAlarm = new("CLOUDWATCH_ALARM");

    public static readonly EventResourceType CloudwatchLog = new("CLOUDWATCH_LOG");

    public static readonly EventResourceType Cloudformation = new("CLOUDFORMATION");

    public static readonly EventResourceType SsmAssociation = new("SSM_ASSOCIATION");

    public TResult Match<TResult>(Func<TResult> onCloudwatchAlarm,
        Func<TResult> onCloudwatchLog,
        Func<TResult> onCloudformation,
        Func<TResult> onSsmAssociation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudwatchAlarm => onCloudwatchAlarm(),
            _ when this == CloudwatchLog => onCloudwatchLog(),
            _ when this == Cloudformation => onCloudformation(),
            _ when this == SsmAssociation => onSsmAssociation(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudwatchAlarm,
        Action onCloudwatchLog,
        Action onCloudformation,
        Action onSsmAssociation,
        Action<string> otherwise)
    {
        if (this == CloudwatchAlarm) onCloudwatchAlarm();
        else if (this == CloudwatchLog) onCloudwatchLog();
        else if (this == Cloudformation) onCloudformation();
        else if (this == SsmAssociation) onSsmAssociation();
        else otherwise(Value);
    }
}
