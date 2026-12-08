using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutMetricData>))]
public sealed class XAmzTargetPutMetricData : OpenStringEnum<XAmzTargetPutMetricData>
{
    private XAmzTargetPutMetricData(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutMetricData GraniteServiceVersion20100801PutMetricData = new(
        "GraniteServiceVersion20100801.PutMetricData");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutMetricData,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GraniteServiceVersion20100801PutMetricData => onGraniteServiceVersion20100801PutMetricData(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutMetricData, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801PutMetricData) onGraniteServiceVersion20100801PutMetricData();
        else otherwise(Value);
    }
}
