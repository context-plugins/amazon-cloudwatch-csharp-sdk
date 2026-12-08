using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record Delivery
{
    /// <summary>
    /// The unique ID that identifies this delivery in your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies this delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The name of the delivery source that is associated with this delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliverySourceName")]
    public string? DeliverySourceName { get; init; }

    /// <summary>
    /// The ARN of the delivery destination that is associated with this delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliveryDestinationArn")]
    public string? DeliveryDestinationArn { get; init; }

    /// <summary>
    /// Displays whether the delivery destination associated with this delivery is CloudWatch Logs, Amazon S3, Firehose, or X-Ray.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliveryDestinationType")]
    public DeliveryDestinationType? DeliveryDestinationType { get; init; }

    /// <summary>
    /// The record fields used in this delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordFields")]
    public IReadOnlyList<string>? RecordFields { get; init; }

    /// <summary>
    /// The field delimiter that is used between record fields when the final output format of a delivery is in Plain, W3C, or Raw format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldDelimiter")]
    public string? FieldDelimiter { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3DeliveryConfiguration")]
    public S3DeliveryConfiguration? S3DeliveryConfiguration { get; init; }

    /// <summary>
    /// The tags that have been assigned to this delivery.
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

    public virtual bool Equals(Delivery? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Arn.ValueEquals(other.Arn)
            && DeliverySourceName.ValueEquals(other.DeliverySourceName)
            && DeliveryDestinationArn.ValueEquals(other.DeliveryDestinationArn)
            && DeliveryDestinationType.ValueEquals(other.DeliveryDestinationType)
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
        hash.AddValue(Id);
        hash.AddValue(Arn);
        hash.AddValue(DeliverySourceName);
        hash.AddValue(DeliveryDestinationArn);
        hash.AddValue(DeliveryDestinationType);
        hash.AddValue(RecordFields);
        hash.AddValue(FieldDelimiter);
        hash.AddValue(S3DeliveryConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
