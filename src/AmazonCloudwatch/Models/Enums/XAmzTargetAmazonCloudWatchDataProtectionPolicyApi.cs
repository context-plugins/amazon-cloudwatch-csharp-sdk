using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchDataProtectionPolicyApi>))]
public sealed class XAmzTargetAmazonCloudWatchDataProtectionPolicyApi : OpenStringEnum<XAmzTargetAmazonCloudWatchDataProtectionPolicyApi>
{
    private XAmzTargetAmazonCloudWatchDataProtectionPolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchDataProtectionPolicyApi Logs20140328DeleteDataProtectionPolicy = new(
        "Logs_20140328.DeleteDataProtectionPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteDataProtectionPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteDataProtectionPolicy => onLogs20140328DeleteDataProtectionPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteDataProtectionPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteDataProtectionPolicy) onLogs20140328DeleteDataProtectionPolicy();
        else otherwise(Value);
    }
}
