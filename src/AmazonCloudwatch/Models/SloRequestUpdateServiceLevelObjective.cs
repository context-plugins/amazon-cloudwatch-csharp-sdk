using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record SloRequestUpdateServiceLevelObjective
{
    /// <summary>
    /// An optional description for the SLO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SliConfig")]
    public ServiceLevelIndicatorConfig? SliConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestBasedSliConfig")]
    public RequestBasedServiceLevelIndicatorConfig? RequestBasedSliConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Goal")]
    public Goal? Goal { get; init; }

    /// <summary>
    /// Use this array to create burn rates for this SLO. Each burn rate is a metric that indicates how fast the service is consuming the error budget, relative to the attainment goal of the SLO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BurnRateConfigurations")]
    public IReadOnlyList<BurnRateConfiguration>? BurnRateConfigurations { get; init; }

    /// <summary>
    /// Indicates whether DevOps Agent will automatically investigate this SLO when it is breached
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoInvestigationEnabled")]
    public bool? AutoInvestigationEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SloRequestUpdateServiceLevelObjective? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && SliConfig.ValueEquals(other.SliConfig)
            && RequestBasedSliConfig.ValueEquals(other.RequestBasedSliConfig)
            && Goal.ValueEquals(other.Goal)
            && BurnRateConfigurations.ValueEquals(other.BurnRateConfigurations)
            && AutoInvestigationEnabled.ValueEquals(other.AutoInvestigationEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(SliConfig);
        hash.AddValue(RequestBasedSliConfig);
        hash.AddValue(Goal);
        hash.AddValue(BurnRateConfigurations);
        hash.AddValue(AutoInvestigationEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
