using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeIndexPolicies>))]
public sealed class XAmzTargetDescribeIndexPolicies : OpenStringEnum<XAmzTargetDescribeIndexPolicies>
{
    private XAmzTargetDescribeIndexPolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeIndexPolicies Logs20140328DescribeIndexPolicies = new(
        "Logs_20140328.DescribeIndexPolicies");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeIndexPolicies, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeIndexPolicies => onLogs20140328DescribeIndexPolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeIndexPolicies, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeIndexPolicies) onLogs20140328DescribeIndexPolicies();
        else otherwise(Value);
    }
}
