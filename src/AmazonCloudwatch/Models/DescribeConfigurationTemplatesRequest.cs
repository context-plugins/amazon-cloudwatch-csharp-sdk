using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record DescribeConfigurationTemplatesRequest
{
    /// <summary>
    /// Use this parameter to filter the response to include only the configuration templates that apply to the Amazon Web Services service that you specify here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public string? Service { get; init; }

    /// <summary>
    /// Use this parameter to filter the response to include only the configuration templates that apply to the log types that you specify here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logTypes")]
    public IReadOnlyList<string>? LogTypes { get; init; }

    /// <summary>
    /// Use this parameter to filter the response to include only the configuration templates that apply to the resource types that you specify here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceTypes")]
    public IReadOnlyList<string>? ResourceTypes { get; init; }

    /// <summary>
    /// Use this parameter to filter the response to include only the configuration templates that apply to the delivery destination types that you specify here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deliveryDestinationTypes")]
    public IReadOnlyList<DeliveryDestinationTypeDescribeConfigurationTemplatesRequest>? DeliveryDestinationTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// Use this parameter to limit the number of configuration templates that are returned in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    public int? Limit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeConfigurationTemplatesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Service.ValueEquals(other.Service)
            && LogTypes.ValueEquals(other.LogTypes)
            && ResourceTypes.ValueEquals(other.ResourceTypes)
            && DeliveryDestinationTypes.ValueEquals(other.DeliveryDestinationTypes)
            && NextToken.ValueEquals(other.NextToken)
            && Limit.ValueEquals(other.Limit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Service);
        hash.AddValue(LogTypes);
        hash.AddValue(ResourceTypes);
        hash.AddValue(DeliveryDestinationTypes);
        hash.AddValue(NextToken);
        hash.AddValue(Limit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
