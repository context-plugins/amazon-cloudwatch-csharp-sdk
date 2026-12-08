using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Limits the returned queries to only those that have the specified status. Valid values are Cancelled, Complete, Failed, Running, and Scheduled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonCloudWatchQueryApi>))]
public sealed class StatusAmazonCloudWatchQueryApi : OpenStringEnum<StatusAmazonCloudWatchQueryApi>
{
    private StatusAmazonCloudWatchQueryApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonCloudWatchQueryApi Scheduled = new("Scheduled");

    public static readonly StatusAmazonCloudWatchQueryApi Running = new("Running");

    public static readonly StatusAmazonCloudWatchQueryApi Complete = new("Complete");

    public static readonly StatusAmazonCloudWatchQueryApi Failed = new("Failed");

    public static readonly StatusAmazonCloudWatchQueryApi Cancelled = new("Cancelled");

    public static readonly StatusAmazonCloudWatchQueryApi Timeout = new("Timeout");

    public static readonly StatusAmazonCloudWatchQueryApi Unknown = new("Unknown");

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
