using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of the most recent execution of the updated scheduled query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LastExecutionStatusUpdateScheduledQueryResponse>))]
public sealed class LastExecutionStatusUpdateScheduledQueryResponse : OpenStringEnum<LastExecutionStatusUpdateScheduledQueryResponse>
{
    private LastExecutionStatusUpdateScheduledQueryResponse(string value) : base(value)
    {
    }

    public static readonly LastExecutionStatusUpdateScheduledQueryResponse Running = new("Running");

    public static readonly LastExecutionStatusUpdateScheduledQueryResponse InvalidQuery = new("InvalidQuery");

    public static readonly LastExecutionStatusUpdateScheduledQueryResponse Complete = new("Complete");

    public static readonly LastExecutionStatusUpdateScheduledQueryResponse Failed = new("Failed");

    public static readonly LastExecutionStatusUpdateScheduledQueryResponse Timeout = new("Timeout");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onInvalidQuery,
        Func<TResult> onComplete,
        Func<TResult> onFailed,
        Func<TResult> onTimeout,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == InvalidQuery => onInvalidQuery(),
            _ when this == Complete => onComplete(),
            _ when this == Failed => onFailed(),
            _ when this == Timeout => onTimeout(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning,
        Action onInvalidQuery,
        Action onComplete,
        Action onFailed,
        Action onTimeout,
        Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == InvalidQuery) onInvalidQuery();
        else if (this == Complete) onComplete();
        else if (this == Failed) onFailed();
        else if (this == Timeout) onTimeout();
        else otherwise(Value);
    }
}
