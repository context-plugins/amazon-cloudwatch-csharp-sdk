using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutDestinationPolicy>))]
public sealed class XAmzTargetPutDestinationPolicy : OpenStringEnum<XAmzTargetPutDestinationPolicy>
{
    private XAmzTargetPutDestinationPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutDestinationPolicy Logs20140328PutDestinationPolicy = new(
        "Logs_20140328.PutDestinationPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutDestinationPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutDestinationPolicy => onLogs20140328PutDestinationPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutDestinationPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328PutDestinationPolicy) onLogs20140328PutDestinationPolicy();
        else otherwise(Value);
    }
}
