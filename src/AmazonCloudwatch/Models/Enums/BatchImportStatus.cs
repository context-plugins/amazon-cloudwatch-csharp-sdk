using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BatchImportStatus>))]
public sealed class BatchImportStatus : OpenStringEnum<BatchImportStatus>
{
    private BatchImportStatus(string value) : base(value)
    {
    }

    public static readonly BatchImportStatus InProgress = new("IN_PROGRESS");

    public static readonly BatchImportStatus Cancelled = new("CANCELLED");

    public static readonly BatchImportStatus Completed = new("COMPLETED");

    public static readonly BatchImportStatus Failed = new("FAILED");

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
