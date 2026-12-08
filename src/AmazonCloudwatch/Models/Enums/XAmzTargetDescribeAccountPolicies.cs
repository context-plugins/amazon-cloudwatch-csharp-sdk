using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAccountPolicies>))]
public sealed class XAmzTargetDescribeAccountPolicies : OpenStringEnum<XAmzTargetDescribeAccountPolicies>
{
    private XAmzTargetDescribeAccountPolicies(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAccountPolicies Logs20140328DescribeAccountPolicies = new(
        "Logs_20140328.DescribeAccountPolicies");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeAccountPolicies,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeAccountPolicies => onLogs20140328DescribeAccountPolicies(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeAccountPolicies, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeAccountPolicies) onLogs20140328DescribeAccountPolicies();
        else otherwise(Value);
    }
}
