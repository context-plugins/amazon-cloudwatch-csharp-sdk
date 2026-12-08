using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of delivery destination. This parameter specifies the target service where log data will be delivered. Valid values include: S3 - Amazon S3 for long-term storage and analytics CWL - CloudWatch Logs for centralized log management FH - Amazon Kinesis Data Firehose for real-time data streaming XRAY - Amazon Web Services X-Ray for distributed tracing and application monitoring The delivery destination type determines the format and configuration options available for log delivery.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryDestinationTypePutDeliveryDestinationRequest>))]
public sealed class DeliveryDestinationTypePutDeliveryDestinationRequest : OpenStringEnum<DeliveryDestinationTypePutDeliveryDestinationRequest>
{
    private DeliveryDestinationTypePutDeliveryDestinationRequest(string value) : base(value)
    {
    }

    public static readonly DeliveryDestinationTypePutDeliveryDestinationRequest S3 = new("S3");

    public static readonly DeliveryDestinationTypePutDeliveryDestinationRequest Cwl = new("CWL");

    public static readonly DeliveryDestinationTypePutDeliveryDestinationRequest Fh = new("FH");

    public static readonly DeliveryDestinationTypePutDeliveryDestinationRequest Xray = new("XRAY");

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
