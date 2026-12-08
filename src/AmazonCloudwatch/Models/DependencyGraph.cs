using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record DependencyGraph
{
    /// <summary>
    /// An array of nodes representing the services, resources, or other entities in the dependency graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Nodes")]
    public IReadOnlyList<Node>? Nodes { get; init; }

    /// <summary>
    /// An array of edges representing the connections and relationships between the nodes in the dependency graph.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Edges")]
    public IReadOnlyList<Edge>? Edges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DependencyGraph? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Nodes.ValueEquals(other.Nodes)
            && Edges.ValueEquals(other.Edges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Nodes);
        hash.AddValue(Edges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
