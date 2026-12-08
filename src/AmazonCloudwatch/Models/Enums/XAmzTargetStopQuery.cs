using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopQuery>))]
public sealed class XAmzTargetStopQuery : OpenStringEnum<XAmzTargetStopQuery>
{
    private XAmzTargetStopQuery(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopQuery Logs20140328StopQuery = new("Logs_20140328.StopQuery");

    public TResult Match<TResult>(Func<TResult> onLogs20140328StopQuery, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328StopQuery => onLogs20140328StopQuery(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328StopQuery, Action<string> otherwise)
    {
        if (this == Logs20140328StopQuery) onLogs20140328StopQuery();
        else otherwise(Value);
    }
}
