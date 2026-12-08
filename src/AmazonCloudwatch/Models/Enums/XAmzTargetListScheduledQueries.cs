using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListScheduledQueries>))]
public sealed class XAmzTargetListScheduledQueries : OpenStringEnum<XAmzTargetListScheduledQueries>
{
    private XAmzTargetListScheduledQueries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListScheduledQueries Logs20140328ListScheduledQueries = new(
        "Logs_20140328.ListScheduledQueries");

    public TResult Match<TResult>(Func<TResult> onLogs20140328ListScheduledQueries, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328ListScheduledQueries => onLogs20140328ListScheduledQueries(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328ListScheduledQueries, Action<string> otherwise)
    {
        if (this == Logs20140328ListScheduledQueries) onLogs20140328ListScheduledQueries();
        else otherwise(Value);
    }
}
