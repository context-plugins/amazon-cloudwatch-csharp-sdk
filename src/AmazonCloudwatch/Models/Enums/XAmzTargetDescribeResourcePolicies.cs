using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeResourcePolicies>))]
public sealed class XAmzTargetDescribeResourcePolicies : OpenStringEnum<XAmzTargetDescribeResourcePolicies>
{
    private XAmzTargetDescribeResourcePolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeResourcePolicies Logs20140328DescribeResourcePolicies = new(
        "Logs_20140328.DescribeResourcePolicies");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeResourcePolicies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeResourcePolicies => onLogs20140328DescribeResourcePolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeResourcePolicies, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeResourcePolicies) onLogs20140328DescribeResourcePolicies();
        else otherwise(Value);
    }
}
