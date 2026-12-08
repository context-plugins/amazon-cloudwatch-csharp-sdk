using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutAccountPolicy>))]
public sealed class XAmzTargetPutAccountPolicy : OpenStringEnum<XAmzTargetPutAccountPolicy>
{
    private XAmzTargetPutAccountPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutAccountPolicy Logs20140328PutAccountPolicy = new(
        "Logs_20140328.PutAccountPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutAccountPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutAccountPolicy => onLogs20140328PutAccountPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutAccountPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328PutAccountPolicy) onLogs20140328PutAccountPolicy();
        else otherwise(Value);
    }
}
