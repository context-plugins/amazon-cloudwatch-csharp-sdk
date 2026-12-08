using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetMetricWidgetImage>))]
public sealed class XAmzTargetGetMetricWidgetImage : OpenStringEnum<XAmzTargetGetMetricWidgetImage>
{
    private XAmzTargetGetMetricWidgetImage(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetMetricWidgetImage GraniteServiceVersion20100801GetMetricWidgetImage = new(
        "GraniteServiceVersion20100801.GetMetricWidgetImage");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetMetricWidgetImage,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801GetMetricWidgetImage => onGraniteServiceVersion20100801GetMetricWidgetImage(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetMetricWidgetImage, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801GetMetricWidgetImage) onGraniteServiceVersion20100801GetMetricWidgetImage();
        else otherwise(Value);
    }
}
