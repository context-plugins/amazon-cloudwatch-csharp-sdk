using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DeliveryDestinationTypeDescribeConfigurationTemplatesRequest>))]
public sealed class DeliveryDestinationTypeDescribeConfigurationTemplatesRequest : OpenStringEnum<DeliveryDestinationTypeDescribeConfigurationTemplatesRequest>
{
    private DeliveryDestinationTypeDescribeConfigurationTemplatesRequest(string value) : base(value)
    {
    }

    public static readonly DeliveryDestinationTypeDescribeConfigurationTemplatesRequest S3 = new("S3");

    public static readonly DeliveryDestinationTypeDescribeConfigurationTemplatesRequest Cwl = new("CWL");

    public static readonly DeliveryDestinationTypeDescribeConfigurationTemplatesRequest Fh = new("FH");

    public static readonly DeliveryDestinationTypeDescribeConfigurationTemplatesRequest Xray = new("XRAY");

    public TResult Match<TResult>(Func<TResult> onS3,
        Func<TResult> onCwl,
        Func<TResult> onFh,
        Func<TResult> onXray,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ when this == Cwl => onCwl(),
            _ when this == Fh => onFh(),
            _ when this == Xray => onXray(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3, Action onCwl, Action onFh, Action onXray, Action<string> otherwise)
    {
        if (this == S3) onS3();
        else if (this == Cwl) onCwl();
        else if (this == Fh) onFh();
        else if (this == Xray) onXray();
        else otherwise(Value);
    }
}
