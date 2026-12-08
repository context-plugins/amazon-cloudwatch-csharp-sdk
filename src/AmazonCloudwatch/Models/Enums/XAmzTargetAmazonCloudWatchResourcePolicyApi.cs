using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchResourcePolicyApi>))]
public sealed class XAmzTargetAmazonCloudWatchResourcePolicyApi : OpenStringEnum<XAmzTargetAmazonCloudWatchResourcePolicyApi>
{
    private XAmzTargetAmazonCloudWatchResourcePolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchResourcePolicyApi Logs20140328DeleteResourcePolicy = new(
        "Logs_20140328.DeleteResourcePolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteResourcePolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteResourcePolicy => onLogs20140328DeleteResourcePolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteResourcePolicy, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteResourcePolicy) onLogs20140328DeleteResourcePolicy();
        else otherwise(Value);
    }
}
