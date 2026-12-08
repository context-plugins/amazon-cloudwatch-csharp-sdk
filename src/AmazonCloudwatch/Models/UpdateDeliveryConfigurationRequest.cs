using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record UpdateDeliveryConfigurationRequest
{
    /// <summary>
    /// The ID of the delivery to be updated by this request.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of record fields to be delivered to the destination, in order. If the delivery's log source has mandatory fields, they must be included in this list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordFields")]
    public IReadOnlyList<string>? RecordFields { get; init; }

    /// <summary>
    /// The field delimiter to use between record fields when the final output format of a delivery is in Plain, W3C, or Raw format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldDelimiter")]
    public string? FieldDelimiter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3DeliveryConfiguration")]
    public S3DeliveryConfiguration? S3DeliveryConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateDeliveryConfigurationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && RecordFields.ValueEquals(other.RecordFields)
            && FieldDelimiter.ValueEquals(other.FieldDelimiter)
            && S3DeliveryConfiguration.ValueEquals(other.S3DeliveryConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(RecordFields);
        hash.AddValue(FieldDelimiter);
        hash.AddValue(S3DeliveryConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
