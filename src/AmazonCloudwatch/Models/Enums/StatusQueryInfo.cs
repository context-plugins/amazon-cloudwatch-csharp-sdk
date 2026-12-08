using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of this query. Possible values are Cancelled, Complete, Failed, Running, Scheduled, and Unknown.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusQueryInfo>))]
public sealed class StatusQueryInfo : OpenStringEnum<StatusQueryInfo>
{
    private StatusQueryInfo(string value) : base(value)
    {
    }

    public static readonly StatusQueryInfo Scheduled = new("Scheduled");

    public static readonly StatusQueryInfo Running = new("Running");

    public static readonly StatusQueryInfo Complete = new("Complete");

    public static readonly StatusQueryInfo Failed = new("Failed");

    public static readonly StatusQueryInfo Cancelled = new("Cancelled");

    public static readonly StatusQueryInfo Timeout = new("Timeout");

    public static readonly StatusQueryInfo Unknown = new("Unknown");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onRunning,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onTimeout,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == Running => onRunning(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Timeout => onTimeout(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled,
        Action onRunning,
        Action onComplete,
        Action onFailed,
        Action onCancelled,
        Action onTimeout,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == Running) onRunning();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == Timeout) onTimeout();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
