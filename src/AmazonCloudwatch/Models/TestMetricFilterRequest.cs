using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record TestMetricFilterRequest
{
    [JsonPropertyName("filterPattern")]
    public required string FilterPattern
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The log event messages to test.
    /// </summary>
    [JsonPropertyName("logEventMessages")]
    public required IReadOnlyList<string> LogEventMessages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestMetricFilterRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FilterPattern.ValueEquals(other.FilterPattern)
            && LogEventMessages.ValueEquals(other.LogEventMessages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FilterPattern);
        hash.AddValue(LogEventMessages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
