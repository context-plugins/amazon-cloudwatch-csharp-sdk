using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutLogEvents>))]
public sealed class XAmzTargetPutLogEvents : OpenStringEnum<XAmzTargetPutLogEvents>
{
    private XAmzTargetPutLogEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutLogEvents Logs20140328PutLogEvents = new("Logs_20140328.PutLogEvents");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutLogEvents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutLogEvents => onLogs20140328PutLogEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutLogEvents, Action<string> otherwise)
    {
        if (this == Logs20140328PutLogEvents) onLogs20140328PutLogEvents();
        else otherwise(Value);
    }
}
