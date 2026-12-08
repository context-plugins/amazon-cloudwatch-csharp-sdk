using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record UpdateComponentRequest
{
    /// <summary>
    /// The name of the resource group.
    /// </summary>
    [JsonPropertyName("ResourceGroupName")]
    public required string ResourceGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the component.
    /// </summary>
    [JsonPropertyName("ComponentName")]
    public required string ComponentName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The new name of the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NewComponentName")]
    public string? NewComponentName { get; init; }

    /// <summary>
    /// The list of resource ARNs that belong to the component.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceList")]
    public IReadOnlyList<string>? ResourceList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateComponentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceGroupName.ValueEquals(other.ResourceGroupName)
            && ComponentName.ValueEquals(other.ComponentName)
            && NewComponentName.ValueEquals(other.NewComponentName)
            && ResourceList.ValueEquals(other.ResourceList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceGroupName);
        hash.AddValue(ComponentName);
        hash.AddValue(NewComponentName);
        hash.AddValue(ResourceList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
