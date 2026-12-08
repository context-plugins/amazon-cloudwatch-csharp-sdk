using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutDestination>))]
public sealed class XAmzTargetPutDestination : OpenStringEnum<XAmzTargetPutDestination>
{
    private XAmzTargetPutDestination(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutDestination Logs20140328PutDestination = new("Logs_20140328.PutDestination");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutDestination, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutDestination => onLogs20140328PutDestination(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutDestination, Action<string> otherwise)
    {
        if (this == Logs20140328PutDestination) onLogs20140328PutDestination();
        else otherwise(Value);
    }
}
