using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record SloRequest
{
    /// <summary>
    /// A name for this SLO.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An optional description for this SLO.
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
    /// A list of key-value pairs to associate with the SLO. You can associate as many as 50 tags with an SLO. To be able to associate tags with the SLO when you create the SLO, you must have the cloudwatch:TagResource permission. Tags can help you organize and categorize your resources. You can also use them to scope user permissions by granting a user permission to access or change only resources with certain tag values.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Use this array to create burn rates for this SLO. Each burn rate is a metric that indicates how fast the service is consuming the error budget, relative to the attainment goal of the SLO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BurnRateConfigurations")]
    public IReadOnlyList<BurnRateConfiguration>? BurnRateConfigurations { get; init; }

    /// <summary>
    /// Set this to true to create a recommended SLO out of the box. When set to true, you don't need to specify the MetricThreshold or ComparisonOperator in the SliConfig or RequestBasedSliConfig. The default value is false. This is supported for SLOs on a service, service operation, or a dependency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateRecommendedSlo")]
    public bool? CreateRecommendedSlo { get; init; }

    /// <summary>
    /// Indicates whether DevOps Agent will automatically investigate this SLO when it is breached
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoInvestigationEnabled")]
    public bool? AutoInvestigationEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SloRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && SliConfig.ValueEquals(other.SliConfig)
            && RequestBasedSliConfig.ValueEquals(other.RequestBasedSliConfig)
            && Goal.ValueEquals(other.Goal)
            && Tags.ValueEquals(other.Tags)
            && BurnRateConfigurations.ValueEquals(other.BurnRateConfigurations)
            && CreateRecommendedSlo.ValueEquals(other.CreateRecommendedSlo)
            && AutoInvestigationEnabled.ValueEquals(other.AutoInvestigationEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(SliConfig);
        hash.AddValue(RequestBasedSliConfig);
        hash.AddValue(Goal);
        hash.AddValue(Tags);
        hash.AddValue(BurnRateConfigurations);
        hash.AddValue(CreateRecommendedSlo);
        hash.AddValue(AutoInvestigationEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
