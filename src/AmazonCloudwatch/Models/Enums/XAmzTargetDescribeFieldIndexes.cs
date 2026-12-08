using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeFieldIndexes>))]
public sealed class XAmzTargetDescribeFieldIndexes : OpenStringEnum<XAmzTargetDescribeFieldIndexes>
{
    private XAmzTargetDescribeFieldIndexes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeFieldIndexes Logs20140328DescribeFieldIndexes = new(
        "Logs_20140328.DescribeFieldIndexes");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeFieldIndexes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeFieldIndexes => onLogs20140328DescribeFieldIndexes(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeFieldIndexes, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeFieldIndexes) onLogs20140328DescribeFieldIndexes();
        else otherwise(Value);
    }
}
