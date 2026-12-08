using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutRetentionPolicy>))]
public sealed class XAmzTargetPutRetentionPolicy : OpenStringEnum<XAmzTargetPutRetentionPolicy>
{
    private XAmzTargetPutRetentionPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutRetentionPolicy Logs20140328PutRetentionPolicy = new(
        "Logs_20140328.PutRetentionPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutRetentionPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutRetentionPolicy => onLogs20140328PutRetentionPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutRetentionPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328PutRetentionPolicy) onLogs20140328PutRetentionPolicy();
        else otherwise(Value);
    }
}
