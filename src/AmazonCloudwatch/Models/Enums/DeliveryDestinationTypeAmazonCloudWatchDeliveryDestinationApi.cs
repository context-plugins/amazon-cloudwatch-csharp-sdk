using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Displays whether this delivery destination is CloudWatch Logs, Amazon S3, Firehose, or X-Ray.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryDestinationTypeAmazonCloudWatchDeliveryDestinationApi>))]
public sealed class DeliveryDestinationTypeAmazonCloudWatchDeliveryDestinationApi : OpenStringEnum<DeliveryDestinationTypeAmazonCloudWatchDeliveryDestinationApi>
{
    private DeliveryDestinationTypeAmazonCloudWatchDeliveryDestinationApi(string value) : base(value)
    {
    }

    public static readonly DeliveryDestinationTypeAmazonCloudWatchDeliveryDestinationApi S3 = new("S3");

    public static readonly DeliveryDestinationTypeAmazonCloudWatchDeliveryDestinationApi Cwl = new("CWL");

    public static readonly DeliveryDestinationTypeAmazonCloudWatchDeliveryDestinationApi Fh = new("FH");

    public static readonly DeliveryDestinationTypeAmazonCloudWatchDeliveryDestinationApi Xray = new("XRAY");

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
