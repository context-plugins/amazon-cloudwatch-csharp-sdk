using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ServiceLevelObjectiveSummary
{
    /// <summary>
    /// The ARN of this service level objective.
    /// </summary>
    [JsonPropertyName("Arn")]
    public required string Arn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the service level objective.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This is a string-to-string map. It can include the following fields. Type designates the type of object this service level objective is for. ResourceType specifies the type of the resource. This field is used only when the value of the Type field is Resource or AWS::Resource. Name specifies the name of the object. This is used only if the value of the Type field is Service, RemoteService, or AWS::Service. Identifier identifies the resource objects of this resource. This is used only if the value of the Type field is Resource or AWS::Resource. Environment specifies the location where this objec
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyAttributes")]
    public IReadOnlyDictionary<string, string>? KeyAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// If this service level objective is specific to a single operation, this field displays the name of that operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationName")]
    public string? OperationName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DependencyConfig")]
    public DependencyConfig? DependencyConfig { get; init; }

    /// <summary>
    /// The date and time that this service level objective was created. It is expressed as the number of milliseconds since Jan 1, 1970 00:00:00 UTC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedTime")]
    public string? CreatedTime { get; init; }

    /// <summary>
    /// Displays whether this is a period-based SLO or a request-based SLO.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EvaluationType")]
    public EvaluationTypeServiceLevelObjectiveSummary? EvaluationType { get; init; }

    /// <summary>
    /// Displays the SLI metric source type for this SLO. Supported types are: Service operation Service dependency Service CloudWatch metric AppMonitor Canary
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricSourceType")]
    public MetricSourceType? MetricSourceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetricSource")]
    public MetricSource? MetricSource { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompositeSliConfig")]
    public CompositeSliConfig? CompositeSliConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceLevelObjectiveSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Name.ValueEquals(other.Name)
            && KeyAttributes.ValueEquals(other.KeyAttributes)
            && OperationName.ValueEquals(other.OperationName)
            && DependencyConfig.ValueEquals(other.DependencyConfig)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && EvaluationType.ValueEquals(other.EvaluationType)
            && MetricSourceType.ValueEquals(other.MetricSourceType)
            && MetricSource.ValueEquals(other.MetricSource)
            && CompositeSliConfig.ValueEquals(other.CompositeSliConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Name);
        hash.AddValue(KeyAttributes);
        hash.AddValue(OperationName);
        hash.AddValue(DependencyConfig);
        hash.AddValue(CreatedTime);
        hash.AddValue(EvaluationType);
        hash.AddValue(MetricSourceType);
        hash.AddValue(MetricSource);
        hash.AddValue(CompositeSliConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
