using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAnomalyDetectors>))]
public sealed class XAmzTargetDescribeAnomalyDetectors : OpenStringEnum<XAmzTargetDescribeAnomalyDetectors>
{
    private XAmzTargetDescribeAnomalyDetectors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAnomalyDetectors GraniteServiceVersion20100801DescribeAnomalyDetectors = new(
        "GraniteServiceVersion20100801.DescribeAnomalyDetectors");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801DescribeAnomalyDetectors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801DescribeAnomalyDetectors => onGraniteServiceVersion20100801DescribeAnomalyDetectors(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801DescribeAnomalyDetectors, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801DescribeAnomalyDetectors) onGraniteServiceVersion20100801DescribeAnomalyDetectors();
        else otherwise(Value);
    }
}
