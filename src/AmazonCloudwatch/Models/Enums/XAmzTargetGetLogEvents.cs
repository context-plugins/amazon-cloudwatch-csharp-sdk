using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetLogEvents>))]
public sealed class XAmzTargetGetLogEvents : OpenStringEnum<XAmzTargetGetLogEvents>
{
    private XAmzTargetGetLogEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetLogEvents Logs20140328GetLogEvents = new("Logs_20140328.GetLogEvents");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetLogEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetLogEvents => onLogs20140328GetLogEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetLogEvents, Action<string> otherwise)
    {
        if (this == Logs20140328GetLogEvents) onLogs20140328GetLogEvents();
        else otherwise(Value);
    }
}
