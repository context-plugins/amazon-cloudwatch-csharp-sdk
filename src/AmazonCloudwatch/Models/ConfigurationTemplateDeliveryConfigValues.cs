using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ConfigurationTemplateDeliveryConfigValues
{
    /// <summary>
    /// The default record fields that will be delivered when a list of record fields is not provided in a CreateDelivery operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordFields")]
    public IReadOnlyList<string>? RecordFields { get; init; }

    /// <summary>
    /// The default field delimiter that is used in a CreateDelivery operation when the field delimiter is not specified in that operation. The field delimiter is used only when the final output delivery is in Plain, W3C, or Raw format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldDelimiter")]
    public string? FieldDelimiter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3DeliveryConfiguration")]
    public S3DeliveryConfiguration? S3DeliveryConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfigurationTemplateDeliveryConfigValues? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecordFields.ValueEquals(other.RecordFields)
            && FieldDelimiter.ValueEquals(other.FieldDelimiter)
            && S3DeliveryConfiguration.ValueEquals(other.S3DeliveryConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecordFields);
        hash.AddValue(FieldDelimiter);
        hash.AddValue(S3DeliveryConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
