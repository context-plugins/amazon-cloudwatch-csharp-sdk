using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record DeliverySource
{
    /// <summary>
    /// The unique name of the delivery source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) that uniquely identifies this delivery source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// This array contains the ARN of the Amazon Web Services resource that sends logs and is represented by this delivery source. Currently, only one ARN can be in the array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceArns")]
    public IReadOnlyList<string>? ResourceArns { get; init; }

    /// <summary>
    /// The Amazon Web Services service that is sending logs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    /// <summary>
    /// The type of log that the source is sending. For valid values for this parameter, see the documentation for the source service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logType")]
    public string? LogType { get; init; }

    /// <summary>
    /// The tags that have been assigned to this delivery source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The map of key-value pairs that configure the delivery source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliverySourceConfiguration")]
    public IReadOnlyDictionary<string, string>? DeliverySourceConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The status of the delivery source. A delivery source can have the status ACTIVE or INACTIVE. Note: This value is defined for selective log types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAmazonCloudWatchDeliverySourceApi? Status { get; init; }

    /// <summary>
    /// The reason for the status of the delivery source. A status reason of RESOURCE_DELETED indicates that the resource associated with the delivery source has been deleted. Note: This value is defined for selective log types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public StatusReason? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeliverySource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Arn.ValueEquals(other.Arn)
            && ResourceArns.ValueEquals(other.ResourceArns)
            && Service.ValueEquals(other.Service)
            && LogType.ValueEquals(other.LogType)
            && Tags.ValueEquals(other.Tags)
            && DeliverySourceConfiguration.ValueEquals(other.DeliverySourceConfiguration)
            && Status.ValueEquals(other.Status)
            && StatusReason.ValueEquals(other.StatusReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Arn);
        hash.AddValue(ResourceArns);
        hash.AddValue(Service);
        hash.AddValue(LogType);
        hash.AddValue(Tags);
        hash.AddValue(DeliverySourceConfiguration);
        hash.AddValue(Status);
        hash.AddValue(StatusReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
