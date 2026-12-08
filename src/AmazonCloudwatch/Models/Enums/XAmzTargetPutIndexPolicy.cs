using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutIndexPolicy>))]
public sealed class XAmzTargetPutIndexPolicy : OpenStringEnum<XAmzTargetPutIndexPolicy>
{
    private XAmzTargetPutIndexPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutIndexPolicy Logs20140328PutIndexPolicy = new("Logs_20140328.PutIndexPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutIndexPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutIndexPolicy => onLogs20140328PutIndexPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutIndexPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328PutIndexPolicy) onLogs20140328PutIndexPolicy();
        else otherwise(Value);
    }
}
