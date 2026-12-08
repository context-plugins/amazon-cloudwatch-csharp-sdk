using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartOTelEnrichment>))]
public sealed class XAmzTargetStartOTelEnrichment : OpenStringEnum<XAmzTargetStartOTelEnrichment>
{
    private XAmzTargetStartOTelEnrichment(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartOTelEnrichment GraniteServiceVersion20100801StartOTelEnrichment = new(
        "GraniteServiceVersion20100801.StartOTelEnrichment");

    public TResult Match<TResult>(Func<TResult> onGraniteServiceVersion20100801StartOTelEnrichment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GraniteServiceVersion20100801StartOTelEnrichment => onGraniteServiceVersion20100801StartOTelEnrichment(),
            _ => otherwise(Value)
        };

    public void Match(Action onGraniteServiceVersion20100801StartOTelEnrichment, Action<string> otherwise)
    {
        if (this ==
            GraniteServiceVersion20100801StartOTelEnrichment) onGraniteServiceVersion20100801StartOTelEnrichment();
        else otherwise(Value);
    }
}
