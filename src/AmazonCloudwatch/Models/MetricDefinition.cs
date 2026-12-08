using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record MetricDefinition
{
    /// <summary>
    /// The ID of this metric definition.
    /// </summary>
    [JsonPropertyName("MetricDefinitionId")]
    public required string MetricDefinitionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the metric that is defined in this structure.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The field within the event object that the metric value is sourced from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValueKey")]
    public string? ValueKey { get; init; }

    /// <summary>
    /// Use this field only if you are sending this metric to CloudWatch. It defines the CloudWatch metric unit that this metric is measured in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnitLabel")]
    public string? UnitLabel { get; init; }

    /// <summary>
    /// This field is a map of field paths to dimension names. It defines the dimensions to associate with this metric in CloudWatch The value of this field is used only if the metric destination is CloudWatch. If the metric destination is Evidently, the value of DimensionKeys is ignored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DimensionKeys")]
    public IReadOnlyDictionary<string, string>? DimensionKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The pattern that defines the metric. RUM checks events that happen in a user's session against the pattern, and events that match the pattern are sent to the metric destination. If the metrics destination is CloudWatch and the event also matches a value in DimensionKeys, then the metric is published with the specified dimensions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventPattern")]
    public string? EventPattern { get; init; }

    /// <summary>
    /// If this metric definition is for a custom metric instead of an extended metric, this field displays the metric namespace that the custom metric is published to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Namespace")]
    public string? Namespace { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MetricDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MetricDefinitionId.ValueEquals(other.MetricDefinitionId)
            && Name.ValueEquals(other.Name)
            && ValueKey.ValueEquals(other.ValueKey)
            && UnitLabel.ValueEquals(other.UnitLabel)
            && DimensionKeys.ValueEquals(other.DimensionKeys)
            && EventPattern.ValueEquals(other.EventPattern)
            && Namespace.ValueEquals(other.Namespace)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MetricDefinitionId);
        hash.AddValue(Name);
        hash.AddValue(ValueKey);
        hash.AddValue(UnitLabel);
        hash.AddValue(DimensionKeys);
        hash.AddValue(EventPattern);
        hash.AddValue(Namespace);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
