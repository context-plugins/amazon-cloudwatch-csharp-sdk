using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetScheduledQueryHistory>))]
public sealed class XAmzTargetGetScheduledQueryHistory : OpenStringEnum<XAmzTargetGetScheduledQueryHistory>
{
    private XAmzTargetGetScheduledQueryHistory(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetScheduledQueryHistory Logs20140328GetScheduledQueryHistory = new(
        "Logs_20140328.GetScheduledQueryHistory");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetScheduledQueryHistory,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetScheduledQueryHistory => onLogs20140328GetScheduledQueryHistory(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetScheduledQueryHistory, Action<string> otherwise)
    {
        if (this == Logs20140328GetScheduledQueryHistory) onLogs20140328GetScheduledQueryHistory();
        else otherwise(Value);
    }
}
