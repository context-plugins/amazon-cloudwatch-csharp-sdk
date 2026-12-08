using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartMetricStreams>))]
public sealed class XAmzTargetStartMetricStreams : OpenStringEnum<XAmzTargetStartMetricStreams>
{
    private XAmzTargetStartMetricStreams(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartMetricStreams GraniteServiceVersion20100801StartMetricStreams = new(
        "GraniteServiceVersion20100801.StartMetricStreams");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801StartMetricStreams,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801StartMetricStreams => onGraniteServiceVersion20100801StartMetricStreams(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801StartMetricStreams, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801StartMetricStreams) onGraniteServiceVersion20100801StartMetricStreams();
        else otherwise(Value);
    }
}
