using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// If the value is LogStreamName, the results are ordered by log stream name. If the value is LastEventTime, the results are ordered by the event time. The default value is LogStreamName. If you order the results by event time, you cannot specify the logStreamNamePrefix parameter. lastEventTimestamp represents the time of the most recent log event in the log stream in CloudWatch Logs. This number is expressed as the number of milliseconds after Jan 1, 1970 00:00:00 UTC. lastEventTimestamp updates on an eventual consistency basis. It typically updates in less than an hour from ingestion, but in ra
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderBy>))]
public sealed class OrderBy : OpenStringEnum<OrderBy>
{
    private OrderBy(string value) : base(value)
    {
    }

    public static readonly OrderBy LogStreamName = new("LogStreamName");

    public static readonly OrderBy LastEventTime = new("LastEventTime");

    public TResult Match<TResult>(Func<TResult> onLogStreamName,
        Func<TResult> onLastEventTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LogStreamName => onLogStreamName(),
            _ when this == LastEventTime => onLastEventTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogStreamName, Action onLastEventTime, Action<string> otherwise)
    {
        if (this == LogStreamName) onLogStreamName();
        else if (this == LastEventTime) onLastEventTime();
        else otherwise(Value);
    }
}
