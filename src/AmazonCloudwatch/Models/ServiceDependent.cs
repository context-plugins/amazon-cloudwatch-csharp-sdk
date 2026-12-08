using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ServiceDependent
{
    /// <summary>
    /// If the invoked entity is an operation on an entity, the name of that dependent operation is displayed here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationName")]
    public string? OperationName { get; init; }

    /// <summary>
    /// This is a string-to-string map. It can include the following fields. Type designates the type of object this is. ResourceType specifies the type of the resource. This field is used only when the value of the Type field is Resource or AWS::Resource. Name specifies the name of the object. This is used only if the value of the Type field is Service, RemoteService, or AWS::Service. Identifier identifies the resource objects of this resource. This is used only if the value of the Type field is Resource or AWS::Resource. Environment specifies the location where this object is hosted, or what it belo
    /// </summary>
    [JsonPropertyName("DependentKeyAttributes")]
    public required IReadOnlyDictionary<string, string> DependentKeyAttributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// If the dependent invoker was a service that invoked it from an operation, the name of that dependent operation is displayed here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DependentOperationName")]
    public string? DependentOperationName { get; init; }

    /// <summary>
    /// An array of structures that each contain information about one metric associated with this service dependent that was discovered by Application Signals.
    /// </summary>
    [JsonPropertyName("MetricReferences")]
    public required IReadOnlyList<MetricReference> MetricReferences
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceDependent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OperationName.ValueEquals(other.OperationName)
            && DependentKeyAttributes.ValueEquals(other.DependentKeyAttributes)
            && DependentOperationName.ValueEquals(other.DependentOperationName)
            && MetricReferences.ValueEquals(other.MetricReferences)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OperationName);
        hash.AddValue(DependentKeyAttributes);
        hash.AddValue(DependentOperationName);
        hash.AddValue(MetricReferences);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
