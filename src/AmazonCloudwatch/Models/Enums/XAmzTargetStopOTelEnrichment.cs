using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopOTelEnrichment>))]
public sealed class XAmzTargetStopOTelEnrichment : OpenStringEnum<XAmzTargetStopOTelEnrichment>
{
    private XAmzTargetStopOTelEnrichment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopOTelEnrichment GraniteServiceVersion20100801StopOTelEnrichment = new(
        "GraniteServiceVersion20100801.StopOTelEnrichment");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801StopOTelEnrichment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801StopOTelEnrichment => onGraniteServiceVersion20100801StopOTelEnrichment(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801StopOTelEnrichment, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801StopOTelEnrichment) onGraniteServiceVersion20100801StopOTelEnrichment();
        else otherwise(Value);
    }
}
