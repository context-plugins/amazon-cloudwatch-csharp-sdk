using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteScheduledQuery>))]
public sealed class XAmzTargetDeleteScheduledQuery : OpenStringEnum<XAmzTargetDeleteScheduledQuery>
{
    private XAmzTargetDeleteScheduledQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteScheduledQuery Logs20140328DeleteScheduledQuery = new(
        "Logs_20140328.DeleteScheduledQuery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteScheduledQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteScheduledQuery => onLogs20140328DeleteScheduledQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteScheduledQuery, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteScheduledQuery) onLogs20140328DeleteScheduledQuery();
        else otherwise(Value);
    }
}
