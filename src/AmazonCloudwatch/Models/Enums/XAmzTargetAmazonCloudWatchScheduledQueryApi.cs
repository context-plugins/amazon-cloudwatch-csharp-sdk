using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchScheduledQueryApi>))]
public sealed class XAmzTargetAmazonCloudWatchScheduledQueryApi : OpenStringEnum<XAmzTargetAmazonCloudWatchScheduledQueryApi>
{
    private XAmzTargetAmazonCloudWatchScheduledQueryApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchScheduledQueryApi Logs20140328CreateScheduledQuery = new(
        "Logs_20140328.CreateScheduledQuery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328CreateScheduledQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328CreateScheduledQuery => onLogs20140328CreateScheduledQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328CreateScheduledQuery, Action<string> otherwise)
    {
        if (this == Logs20140328CreateScheduledQuery) onLogs20140328CreateScheduledQuery();
        else otherwise(Value);
    }
}
