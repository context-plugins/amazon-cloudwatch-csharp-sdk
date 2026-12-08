using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLogGroups>))]
public sealed class XAmzTargetDescribeLogGroups : OpenStringEnum<XAmzTargetDescribeLogGroups>
{
    private XAmzTargetDescribeLogGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLogGroups Logs20140328DescribeLogGroups = new(
        "Logs_20140328.DescribeLogGroups");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeLogGroups, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeLogGroups => onLogs20140328DescribeLogGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeLogGroups, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeLogGroups) onLogs20140328DescribeLogGroups();
        else otherwise(Value);
    }
}
