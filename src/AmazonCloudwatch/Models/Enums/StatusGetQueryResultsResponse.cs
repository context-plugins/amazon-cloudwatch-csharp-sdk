using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of the most recent running of the query. Possible values are Cancelled, Complete, Failed, Running, Scheduled, Timeout, and Unknown. Queries time out after 60 minutes of runtime. To avoid having your queries time out, reduce the time range being searched or partition your query into a number of queries.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetQueryResultsResponse>))]
public sealed class StatusGetQueryResultsResponse : OpenStringEnum<StatusGetQueryResultsResponse>
{
    private StatusGetQueryResultsResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetQueryResultsResponse Scheduled = new("Scheduled");

    public static readonly StatusGetQueryResultsResponse Running = new("Running");

    public static readonly StatusGetQueryResultsResponse Complete = new("Complete");

    public static readonly StatusGetQueryResultsResponse Failed = new("Failed");

    public static readonly StatusGetQueryResultsResponse Cancelled = new("Cancelled");

    public static readonly StatusGetQueryResultsResponse Timeout = new("Timeout");

    public static readonly StatusGetQueryResultsResponse Unknown = new("Unknown");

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
