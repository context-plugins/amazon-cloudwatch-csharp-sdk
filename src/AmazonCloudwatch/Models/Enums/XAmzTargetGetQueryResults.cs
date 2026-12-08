using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetQueryResults>))]
public sealed class XAmzTargetGetQueryResults : OpenStringEnum<XAmzTargetGetQueryResults>
{
    private XAmzTargetGetQueryResults(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetQueryResults Logs20140328GetQueryResults = new("Logs_20140328.GetQueryResults");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetQueryResults, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetQueryResults => onLogs20140328GetQueryResults(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetQueryResults, Action<string> otherwise)
    {
        if (this == Logs20140328GetQueryResults) onLogs20140328GetQueryResults();
        else otherwise(Value);
    }
}
