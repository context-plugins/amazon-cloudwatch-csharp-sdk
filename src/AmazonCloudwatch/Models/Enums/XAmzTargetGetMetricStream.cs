using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetMetricStream>))]
public sealed class XAmzTargetGetMetricStream : OpenStringEnum<XAmzTargetGetMetricStream>
{
    private XAmzTargetGetMetricStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetMetricStream GraniteServiceVersion20100801GetMetricStream = new(
        "GraniteServiceVersion20100801.GetMetricStream");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetMetricStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801GetMetricStream => onGraniteServiceVersion20100801GetMetricStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetMetricStream, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801GetMetricStream) onGraniteServiceVersion20100801GetMetricStream();
        else otherwise(Value);
    }
}
