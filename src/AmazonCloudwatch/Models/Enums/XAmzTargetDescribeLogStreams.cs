using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeLogStreams>))]
public sealed class XAmzTargetDescribeLogStreams : OpenStringEnum<XAmzTargetDescribeLogStreams>
{
    private XAmzTargetDescribeLogStreams(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeLogStreams Logs20140328DescribeLogStreams = new(
        "Logs_20140328.DescribeLogStreams");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeLogStreams, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeLogStreams => onLogs20140328DescribeLogStreams(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeLogStreams, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeLogStreams) onLogs20140328DescribeLogStreams();
        else otherwise(Value);
    }
}
