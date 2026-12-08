using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateScheduledQuery>))]
public sealed class XAmzTargetUpdateScheduledQuery : OpenStringEnum<XAmzTargetUpdateScheduledQuery>
{
    private XAmzTargetUpdateScheduledQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateScheduledQuery Logs20140328UpdateScheduledQuery = new(
        "Logs_20140328.UpdateScheduledQuery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328UpdateScheduledQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328UpdateScheduledQuery => onLogs20140328UpdateScheduledQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328UpdateScheduledQuery, Action<string> otherwise)
    {
        if (this == Logs20140328UpdateScheduledQuery) onLogs20140328UpdateScheduledQuery();
        else otherwise(Value);
    }
}
