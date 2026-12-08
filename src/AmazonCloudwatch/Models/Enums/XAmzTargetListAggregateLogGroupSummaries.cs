using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAggregateLogGroupSummaries>))]
public sealed class XAmzTargetListAggregateLogGroupSummaries : OpenStringEnum<XAmzTargetListAggregateLogGroupSummaries>
{
    private XAmzTargetListAggregateLogGroupSummaries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAggregateLogGroupSummaries Logs20140328ListAggregateLogGroupSummaries = new(
        "Logs_20140328.ListAggregateLogGroupSummaries");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListAggregateLogGroupSummaries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328ListAggregateLogGroupSummaries => onLogs20140328ListAggregateLogGroupSummaries(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListAggregateLogGroupSummaries, Action<string> otherwise)
    {
        if (this == Logs20140328ListAggregateLogGroupSummaries) onLogs20140328ListAggregateLogGroupSummaries();
        else otherwise(Value);
    }
}
