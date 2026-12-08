using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetMetricData>))]
public sealed class XAmzTargetGetMetricData : OpenStringEnum<XAmzTargetGetMetricData>
{
    private XAmzTargetGetMetricData(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetMetricData GraniteServiceVersion20100801GetMetricData = new(
        "GraniteServiceVersion20100801.GetMetricData");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetMetricData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801GetMetricData => onGraniteServiceVersion20100801GetMetricData(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetMetricData, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801GetMetricData) onGraniteServiceVersion20100801GetMetricData();
        else otherwise(Value);
    }
}
