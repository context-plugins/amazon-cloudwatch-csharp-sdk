using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current status of the import batch. Valid values are IN_PROGRESS, CANCELLED, COMPLETED and FAILED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonCloudWatchOperationsApi>))]
public sealed class StatusAmazonCloudWatchOperationsApi : OpenStringEnum<StatusAmazonCloudWatchOperationsApi>
{
    private StatusAmazonCloudWatchOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonCloudWatchOperationsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonCloudWatchOperationsApi Cancelled = new("CANCELLED");

    public static readonly StatusAmazonCloudWatchOperationsApi Completed = new("COMPLETED");

    public static readonly StatusAmazonCloudWatchOperationsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onCancelled,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onCancelled,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Cancelled) onCancelled();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
