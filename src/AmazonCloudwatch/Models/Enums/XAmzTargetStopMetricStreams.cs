using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopMetricStreams>))]
public sealed class XAmzTargetStopMetricStreams : OpenStringEnum<XAmzTargetStopMetricStreams>
{
    private XAmzTargetStopMetricStreams(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopMetricStreams GraniteServiceVersion20100801StopMetricStreams = new(
        "GraniteServiceVersion20100801.StopMetricStreams");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801StopMetricStreams,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801StopMetricStreams => onGraniteServiceVersion20100801StopMetricStreams(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801StopMetricStreams, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801StopMetricStreams) onGraniteServiceVersion20100801StopMetricStreams();
        else otherwise(Value);
    }
}
