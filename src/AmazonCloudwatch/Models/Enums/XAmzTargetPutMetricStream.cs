using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutMetricStream>))]
public sealed class XAmzTargetPutMetricStream : OpenStringEnum<XAmzTargetPutMetricStream>
{
    private XAmzTargetPutMetricStream(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutMetricStream GraniteServiceVersion20100801PutMetricStream = new(
        "GraniteServiceVersion20100801.PutMetricStream");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801PutMetricStream,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801PutMetricStream => onGraniteServiceVersion20100801PutMetricStream(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801PutMetricStream, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801PutMetricStream) onGraniteServiceVersion20100801PutMetricStream();
        else otherwise(Value);
    }
}
