using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record BudgetReportRequest
{
    /// <summary>
    /// The date and time that you want the report to be for. It is expressed as the number of milliseconds since Jan 1, 1970 00:00:00 UTC.
    /// </summary>
    [JsonPropertyName("Timestamp")]
    public required string Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array containing the IDs of the service level objectives that you want to include in the report.
    /// </summary>
    [JsonPropertyName("SloIds")]
    public required IReadOnlyList<string> SloIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BudgetReportRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Timestamp.ValueEquals(other.Timestamp)
            && SloIds.ValueEquals(other.SloIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Timestamp);
        hash.AddValue(SloIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
