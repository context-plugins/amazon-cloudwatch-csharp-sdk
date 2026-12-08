using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateOTelEnrichment>))]
public sealed class XAmzTargetUpdateOTelEnrichment : OpenStringEnum<XAmzTargetUpdateOTelEnrichment>
{
    private XAmzTargetUpdateOTelEnrichment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateOTelEnrichment GraniteServiceVersion20100801UpdateOTelEnrichment = new(
        "GraniteServiceVersion20100801.UpdateOTelEnrichment");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801UpdateOTelEnrichment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801UpdateOTelEnrichment => onGraniteServiceVersion20100801UpdateOTelEnrichment(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801UpdateOTelEnrichment, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801UpdateOTelEnrichment) onGraniteServiceVersion20100801UpdateOTelEnrichment();
        else otherwise(Value);
    }
}
