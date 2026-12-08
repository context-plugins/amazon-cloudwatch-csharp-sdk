using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current status of the alarm mute rule. Valid values are SCHEDULED, ACTIVE, or EXPIRED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Scheduled = new("SCHEDULED");

    public static readonly Status Active = new("ACTIVE");

    public static readonly Status Expired = new("EXPIRED");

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
