using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutResourcePolicy>))]
public sealed class XAmzTargetPutResourcePolicy : OpenStringEnum<XAmzTargetPutResourcePolicy>
{
    private XAmzTargetPutResourcePolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutResourcePolicy Logs20140328PutResourcePolicy = new(
        "Logs_20140328.PutResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutResourcePolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutResourcePolicy => onLogs20140328PutResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutResourcePolicy, Action<string> otherwise)
    {
        if (this == Logs20140328PutResourcePolicy) onLogs20140328PutResourcePolicy();
        else otherwise(Value);
    }
}
