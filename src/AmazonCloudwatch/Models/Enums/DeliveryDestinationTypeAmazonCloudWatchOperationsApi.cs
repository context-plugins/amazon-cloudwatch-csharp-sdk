using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// A string specifying which destination type this configuration template applies to.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DeliveryDestinationTypeAmazonCloudWatchOperationsApi>))]
public sealed class DeliveryDestinationTypeAmazonCloudWatchOperationsApi : OpenStringEnum<DeliveryDestinationTypeAmazonCloudWatchOperationsApi>
{
    private DeliveryDestinationTypeAmazonCloudWatchOperationsApi(string value) : base(value)
    {
    }

    public static readonly DeliveryDestinationTypeAmazonCloudWatchOperationsApi S3 = new("S3");

    public static readonly DeliveryDestinationTypeAmazonCloudWatchOperationsApi Cwl = new("CWL");

    public static readonly DeliveryDestinationTypeAmazonCloudWatchOperationsApi Fh = new("FH");

    public static readonly DeliveryDestinationTypeAmazonCloudWatchOperationsApi Xray = new("XRAY");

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
