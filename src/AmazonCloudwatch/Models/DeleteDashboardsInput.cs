using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DeleteDashboardsInput
{
    /// <summary>
    /// The dashboards to be deleted. This parameter is required.
    /// </summary>
    [JsonPropertyName("DashboardNames")]
    public required IReadOnlyList<string> DashboardNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteDashboardsInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DashboardNames.ValueEquals(other.DashboardNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DashboardNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
