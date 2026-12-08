using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The final status of the import task. This will be set to CANCELLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ImportStatus>))]
public sealed class ImportStatus : OpenStringEnum<ImportStatus>
{
    private ImportStatus(string value) : base(value)
    {
    }

    public static readonly ImportStatus InProgress = new("IN_PROGRESS");

    public static readonly ImportStatus Cancelled = new("CANCELLED");

    public static readonly ImportStatus Completed = new("COMPLETED");

    public static readonly ImportStatus Failed = new("FAILED");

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
