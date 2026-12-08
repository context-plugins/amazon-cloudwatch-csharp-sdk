using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record CreateDeliveryRequest
{
    /// <summary>
    /// The name of the delivery source to use for this delivery.
    /// </summary>
    [JsonPropertyName("deliverySourceName")]
    public required string DeliverySourceName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the delivery destination to use for this delivery.
    /// </summary>
    [JsonPropertyName("deliveryDestinationArn")]
    public required string DeliveryDestinationArn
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

    /// <summary>
    /// An optional list of key-value pairs to associate with the resource. For more information about tagging, see Tagging Amazon Web Services resources
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateDeliveryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DeliverySourceName.ValueEquals(other.DeliverySourceName)
            && DeliveryDestinationArn.ValueEquals(other.DeliveryDestinationArn)
            && RecordFields.ValueEquals(other.RecordFields)
            && FieldDelimiter.ValueEquals(other.FieldDelimiter)
            && S3DeliveryConfiguration.ValueEquals(other.S3DeliveryConfiguration)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DeliverySourceName);
        hash.AddValue(DeliveryDestinationArn);
        hash.AddValue(RecordFields);
        hash.AddValue(FieldDelimiter);
        hash.AddValue(S3DeliveryConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
