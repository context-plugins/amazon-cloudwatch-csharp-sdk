using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCloudWatchOTelEnrichmentApi>))]
public sealed class XAmzTargetAmazonCloudWatchOTelEnrichmentApi : OpenStringEnum<XAmzTargetAmazonCloudWatchOTelEnrichmentApi>
{
    private XAmzTargetAmazonCloudWatchOTelEnrichmentApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCloudWatchOTelEnrichmentApi GraniteServiceVersion20100801GetOTelEnrichment = new(
        "GraniteServiceVersion20100801.GetOTelEnrichment");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801GetOTelEnrichment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801GetOTelEnrichment => onGraniteServiceVersion20100801GetOTelEnrichment(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801GetOTelEnrichment, Action<string> otherwise)
    {
        if (this == GraniteServiceVersion20100801GetOTelEnrichment) onGraniteServiceVersion20100801GetOTelEnrichment();
        else otherwise(Value);
    }
}
