using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDataProtectionPolicy>))]
public sealed class XAmzTargetGetDataProtectionPolicy : OpenStringEnum<XAmzTargetGetDataProtectionPolicy>
{
    private XAmzTargetGetDataProtectionPolicy(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDataProtectionPolicy Logs20140328GetDataProtectionPolicy = new(
        "Logs_20140328.GetDataProtectionPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328GetDataProtectionPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328GetDataProtectionPolicy => onLogs20140328GetDataProtectionPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328GetDataProtectionPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328GetDataProtectionPolicy) onLogs20140328GetDataProtectionPolicy();
        else otherwise(Value);
    }
}
