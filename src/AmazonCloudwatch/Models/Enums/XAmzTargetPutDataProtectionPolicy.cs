using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutDataProtectionPolicy>))]
public sealed class XAmzTargetPutDataProtectionPolicy : OpenStringEnum<XAmzTargetPutDataProtectionPolicy>
{
    private XAmzTargetPutDataProtectionPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutDataProtectionPolicy Logs20140328PutDataProtectionPolicy = new(
        "Logs_20140328.PutDataProtectionPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328PutDataProtectionPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328PutDataProtectionPolicy => onLogs20140328PutDataProtectionPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328PutDataProtectionPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328PutDataProtectionPolicy) onLogs20140328PutDataProtectionPolicy();
        else otherwise(Value);
    }
}
