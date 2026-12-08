using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ConfigurationTemplate
{
    /// <summary>
    /// A string specifying which service this configuration template applies to. For more information about supported services see Enable logging from Amazon Web Services services..
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    /// <summary>
    /// A string specifying which log type this configuration template applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logType")]
    public string? LogType { get; init; }

    /// <summary>
    /// A string specifying which resource type this configuration template applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// A string specifying which destination type this configuration template applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliveryDestinationType")]
    public DeliveryDestinationTypeAmazonCloudWatchOperationsApi? DeliveryDestinationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultDeliveryConfigValues")]
    public ConfigurationTemplateDeliveryConfigValues? DefaultDeliveryConfigValues { get; init; }

    /// <summary>
    /// The allowed fields that a caller can use in the recordFields parameter of a CreateDelivery or UpdateDeliveryConfiguration operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedFields")]
    public IReadOnlyList<RecordField>? AllowedFields { get; init; }

    /// <summary>
    /// The list of delivery destination output formats that are supported by this log source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedOutputFormats")]
    public IReadOnlyList<AllowedOutputFormat>? AllowedOutputFormats { get; init; }

    /// <summary>
    /// The action permissions that a caller needs to have to be able to successfully create a delivery source on the desired resource type when calling PutDeliverySource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedActionForAllowVendedLogsDeliveryForResource")]
    public string? AllowedActionForAllowVendedLogsDeliveryForResource { get; init; }

    /// <summary>
    /// The valid values that a caller can use as field delimiters when calling CreateDelivery or UpdateDeliveryConfiguration on a delivery that delivers in Plain, W3C, or Raw format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedFieldDelimiters")]
    public IReadOnlyList<string>? AllowedFieldDelimiters { get; init; }

    /// <summary>
    /// The list of variable fields that can be used in the suffix path of a delivery that delivers to an S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowedSuffixPathFields")]
    public IReadOnlyList<string>? AllowedSuffixPathFields { get; init; }

    /// <summary>
    /// The schema of the delivery source configuration that is available for this log type. Each element describes a configuration that can be set when calling PutDeliverySource, including the configuration name, type, and default value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliverySourceConfiguration")]
    public IReadOnlyList<DeliverySourceConfigurationSchema>? DeliverySourceConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3TablesIntegration")]
    public S3TablesIntegration? S3TablesIntegration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConfigurationTemplate? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Service.ValueEquals(other.Service)
            && LogType.ValueEquals(other.LogType)
            && ResourceType.ValueEquals(other.ResourceType)
            && DeliveryDestinationType.ValueEquals(other.DeliveryDestinationType)
            && DefaultDeliveryConfigValues.ValueEquals(other.DefaultDeliveryConfigValues)
            && AllowedFields.ValueEquals(other.AllowedFields)
            && AllowedOutputFormats.ValueEquals(other.AllowedOutputFormats)
            && AllowedActionForAllowVendedLogsDeliveryForResource.ValueEquals(
                other.AllowedActionForAllowVendedLogsDeliveryForResource)
            && AllowedFieldDelimiters.ValueEquals(other.AllowedFieldDelimiters)
            && AllowedSuffixPathFields.ValueEquals(other.AllowedSuffixPathFields)
            && DeliverySourceConfiguration.ValueEquals(other.DeliverySourceConfiguration)
            && S3TablesIntegration.ValueEquals(other.S3TablesIntegration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Service);
        hash.AddValue(LogType);
        hash.AddValue(ResourceType);
        hash.AddValue(DeliveryDestinationType);
        hash.AddValue(DefaultDeliveryConfigValues);
        hash.AddValue(AllowedFields);
        hash.AddValue(AllowedOutputFormats);
        hash.AddValue(AllowedActionForAllowVendedLogsDeliveryForResource);
        hash.AddValue(AllowedFieldDelimiters);
        hash.AddValue(AllowedSuffixPathFields);
        hash.AddValue(DeliverySourceConfiguration);
        hash.AddValue(S3TablesIntegration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
