using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ListIntegrationsResponse
{
    /// <summary>
    /// An array, where each object in the array contains information about one CloudWatch Logs integration in this account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrationSummaries")]
    public IReadOnlyList<IntegrationSummary>? IntegrationSummaries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListIntegrationsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IntegrationSummaries.ValueEquals(other.IntegrationSummaries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IntegrationSummaries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
