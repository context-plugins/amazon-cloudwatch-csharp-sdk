using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListMetricStreams>))]
public sealed class XAmzTargetListMetricStreams : OpenStringEnum<XAmzTargetListMetricStreams>
{
    private XAmzTargetListMetricStreams(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListMetricStreams GraniteServiceVersion20100801ListMetricStreams = new(
        "GraniteServiceVersion20100801.ListMetricStreams");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801ListMetricStreams,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801ListMetricStreams => onGraniteServiceVersion20100801ListMetricStreams(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801ListMetricStreams, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801ListMetricStreams) onGraniteServiceVersion20100801ListMetricStreams();
        else otherwise(Value);
    }
}
