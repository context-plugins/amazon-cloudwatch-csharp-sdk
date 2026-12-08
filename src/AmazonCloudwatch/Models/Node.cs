using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record Node
{
    /// <summary>
    /// The key attributes that identify this node, including Type, Name, and Environment information.
    /// </summary>
    [JsonPropertyName("KeyAttributes")]
    public required IReadOnlyDictionary<string, string> KeyAttributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The name of the entity represented by this node.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for this node within the dependency graph.
    /// </summary>
    [JsonPropertyName("NodeId")]
    public required string NodeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The operation associated with this node, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operation")]
    public string? Operation { get; init; }

    /// <summary>
    /// The type of entity represented by this node, such as Service or Resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The duration or processing time associated with this node, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public double? Duration { get; init; }

    /// <summary>
    /// The status of the entity represented by this node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Node? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyAttributes.ValueEquals(other.KeyAttributes)
            && Name.ValueEquals(other.Name)
            && NodeId.ValueEquals(other.NodeId)
            && Operation.ValueEquals(other.Operation)
            && Type.ValueEquals(other.Type)
            && Duration.ValueEquals(other.Duration)
            && Status.ValueEquals(other.Status)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyAttributes);
        hash.AddValue(Name);
        hash.AddValue(NodeId);
        hash.AddValue(Operation);
        hash.AddValue(Type);
        hash.AddValue(Duration);
        hash.AddValue(Status);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
