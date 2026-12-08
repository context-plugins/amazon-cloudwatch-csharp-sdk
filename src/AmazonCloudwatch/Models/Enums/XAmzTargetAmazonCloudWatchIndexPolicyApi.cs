using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchIndexPolicyApi>))]
public sealed class XAmzTargetAmazonCloudWatchIndexPolicyApi : OpenStringEnum<XAmzTargetAmazonCloudWatchIndexPolicyApi>
{
    private XAmzTargetAmazonCloudWatchIndexPolicyApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchIndexPolicyApi Logs20140328DeleteIndexPolicy = new(
        "Logs_20140328.DeleteIndexPolicy");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DeleteIndexPolicy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DeleteIndexPolicy => onLogs20140328DeleteIndexPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DeleteIndexPolicy, Action<string> otherwise)
    {
        if (this == Logs20140328DeleteIndexPolicy) onLogs20140328DeleteIndexPolicy();
        else otherwise(Value);
    }
}
