using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ManagedRuleState
{
    /// <summary>
    /// The name of the Contributor Insights rule that contains data for the specified Amazon Web Services resource.
    /// </summary>
    [JsonPropertyName("RuleName")]
    public required string RuleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether the rule is enabled or disabled.
    /// </summary>
    [JsonPropertyName("State")]
    public required string State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
