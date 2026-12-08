using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ServiceLevelObjective
{
    /// <summary>
    /// The ARN of this SLO.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of this SLO.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description that you created for this SLO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The date and time that this SLO was created. When used in a raw HTTP Query API, it is formatted as yyyy-MM-dd'T'HH:mm:ss. For example, 2019-07-01T23:59:59.
    /// </summary>
    [JsonPropertyName("CreatedTime")]
    public required string CreatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time that this SLO was most recently updated. When used in a raw HTTP Query API, it is formatted as yyyy-MM-dd'T'HH:mm:ss. For example, 2019-07-01T23:59:59.
    /// </summary>
    [JsonPropertyName("LastUpdatedTime")]
    public required string LastUpdatedTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sli")]
    public ServiceLevelIndicator? Sli { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestBasedSli")]
    public RequestBasedServiceLevelIndicator? RequestBasedSli { get; init; }

    /// <summary>
    /// Displays whether this is a period-based SLO or a request-based SLO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationType")]
    public EvaluationTypeServiceLevelObjectiveSummary? EvaluationType { get; init; }

    [JsonPropertyName("Goal")]
    public required Goal Goal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Each object in this array defines the length of the look-back window used to calculate one burn rate metric for this SLO. The burn rate measures how fast the service is consuming the error budget, relative to the attainment goal of the SLO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BurnRateConfigurations")]
    public IReadOnlyList<BurnRateConfiguration>? BurnRateConfigurations { get; init; }

    /// <summary>
    /// Displays the SLI metric source type for this SLO. Supported types are: Service operation Service dependency Service CloudWatch metric AppMonitor Canary
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricSourceType")]
    public MetricSourceType? MetricSourceType { get; init; }

    /// <summary>
    /// Indicates whether DevOps Agent will automatically investigate this SLO when it is breached
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoInvestigationEnabled")]
    public bool? AutoInvestigationEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceLevelObjective? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastUpdatedTime.ValueEquals(other.LastUpdatedTime)
            && Sli.ValueEquals(other.Sli)
            && RequestBasedSli.ValueEquals(other.RequestBasedSli)
            && EvaluationType.ValueEquals(other.EvaluationType)
            && Goal.ValueEquals(other.Goal)
            && BurnRateConfigurations.ValueEquals(other.BurnRateConfigurations)
            && MetricSourceType.ValueEquals(other.MetricSourceType)
            && AutoInvestigationEnabled.ValueEquals(other.AutoInvestigationEnabled)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastUpdatedTime);
        hash.AddValue(Sli);
        hash.AddValue(RequestBasedSli);
        hash.AddValue(EvaluationType);
        hash.AddValue(Goal);
        hash.AddValue(BurnRateConfigurations);
        hash.AddValue(MetricSourceType);
        hash.AddValue(AutoInvestigationEnabled);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
