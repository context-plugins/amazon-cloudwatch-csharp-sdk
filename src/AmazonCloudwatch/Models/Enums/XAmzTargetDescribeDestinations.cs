using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeDestinations>))]
public sealed class XAmzTargetDescribeDestinations : OpenStringEnum<XAmzTargetDescribeDestinations>
{
    private XAmzTargetDescribeDestinations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeDestinations Logs20140328DescribeDestinations = new(
        "Logs_20140328.DescribeDestinations");

    public TResult Match<TResult>(Func<TResult> onLogs20140328DescribeDestinations, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Logs20140328DescribeDestinations => onLogs20140328DescribeDestinations(),
            _ => otherwise(Value)
        };

    public void Match(Action onLogs20140328DescribeDestinations, Action<string> otherwise)
    {
        if (this == Logs20140328DescribeDestinations) onLogs20140328DescribeDestinations();
        else otherwise(Value);
    }
}
