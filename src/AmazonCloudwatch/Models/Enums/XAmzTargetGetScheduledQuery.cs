using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetScheduledQuery>))]
public sealed class XAmzTargetGetScheduledQuery : OpenStringEnum<XAmzTargetGetScheduledQuery>
{
    private XAmzTargetGetScheduledQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetScheduledQuery Logs20140328GetScheduledQuery = new(
        "Logs_20140328.GetScheduledQuery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetScheduledQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetScheduledQuery => onLogs20140328GetScheduledQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetScheduledQuery, Action<string> otherwise)
    {
        if (this == Logs20140328GetScheduledQuery) onLogs20140328GetScheduledQuery();
        else otherwise(Value);
    }
}
