using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status code of the export task. Specifying a status code filters the results to zero or more export tasks.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCodeAmazonCloudWatchExportTaskApi>))]
public sealed class StatusCodeAmazonCloudWatchExportTaskApi : OpenStringEnum<StatusCodeAmazonCloudWatchExportTaskApi>
{
    private StatusCodeAmazonCloudWatchExportTaskApi(string value) : base(value)
    {
    }

    public static readonly StatusCodeAmazonCloudWatchExportTaskApi Cancelled = new("CANCELLED");

    public static readonly StatusCodeAmazonCloudWatchExportTaskApi Completed = new("COMPLETED");

    public static readonly StatusCodeAmazonCloudWatchExportTaskApi Failed = new("FAILED");

    public static readonly StatusCodeAmazonCloudWatchExportTaskApi Pending = new("PENDING");

    public static readonly StatusCodeAmazonCloudWatchExportTaskApi PendingCancel = new("PENDING_CANCEL");

    public static readonly StatusCodeAmazonCloudWatchExportTaskApi Running = new("RUNNING");

    public TResult Match<TResult>(Func<TResult> onCancelled,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onPending,
        Func<TResult> onPendingCancel,
        Func<TResult> onRunning,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cancelled => onCancelled(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Pending => onPending(),
            _ when this == PendingCancel => onPendingCancel(),
            _ when this == Running => onRunning(),
            _ => otherwise(Value)
        };

    public void Match(Action onCancelled,
        Action onCompleted,
        Action onFailed,
        Action onPending,
        Action onPendingCancel,
        Action onRunning,
        Action<string> otherwise)
    {
        if (this == Cancelled) onCancelled();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Pending) onPending();
        else if (this == PendingCancel) onPendingCancel();
        else if (this == Running) onRunning();
        else otherwise(Value);
    }
}
