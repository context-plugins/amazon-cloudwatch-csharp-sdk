using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ApplicationComponent
{
    /// <summary>
    /// The name of the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComponentName")]
    public string? ComponentName { get; init; }

    /// <summary>
    /// If logging is supported for the resource type, indicates whether the component has configured logs to be monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComponentRemarks")]
    public string? ComponentRemarks { get; init; }

    /// <summary>
    /// The resource type. Supported resource types include EC2 instances, Auto Scaling group, Classic ELB, Application ELB, and SQS Queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// The operating system of the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OsType")]
    public OsType? OsType { get; init; }

    /// <summary>
    /// The stack tier of the application component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tier")]
    public Tier? Tier { get; init; }

    /// <summary>
    /// Indicates whether the application component is monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Monitor")]
    public bool? Monitor { get; init; }

    /// <summary>
    /// Workloads detected in the application component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DetectedWorkload")]
    public IReadOnlyDictionary<string, string>? DetectedWorkload
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApplicationComponent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ComponentName.ValueEquals(other.ComponentName)
            && ComponentRemarks.ValueEquals(other.ComponentRemarks)
            && ResourceType.ValueEquals(other.ResourceType)
            && OsType.ValueEquals(other.OsType)
            && Tier.ValueEquals(other.Tier)
            && Monitor.ValueEquals(other.Monitor)
            && DetectedWorkload.ValueEquals(other.DetectedWorkload)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ComponentName);
        hash.AddValue(ComponentRemarks);
        hash.AddValue(ResourceType);
        hash.AddValue(OsType);
        hash.AddValue(Tier);
        hash.AddValue(Monitor);
        hash.AddValue(DetectedWorkload);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
