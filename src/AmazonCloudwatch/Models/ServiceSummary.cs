using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ServiceSummary
{
    /// <summary>
    /// This is a string-to-string map that help identify the objects discovered by Application Signals. It can include the following fields. Type designates the type of object this is. ResourceType specifies the type of the resource. This field is used only when the value of the Type field is Resource or AWS::Resource. Name specifies the name of the object. This is used only if the value of the Type field is Service, RemoteService, or AWS::Service. Identifier identifies the resource objects of this resource. This is used only if the value of the Type field is Resource or AWS::Resource. Environment sp
    /// </summary>
    [JsonPropertyName("KeyAttributes")]
    public required IReadOnlyDictionary<string, string> KeyAttributes
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// This structure contains one or more string-to-string maps that help identify this service. It can include platform attributes, application attributes, and telemetry attributes. Platform attributes contain information the service's platform. PlatformType defines the hosted-in platform. EKS.Cluster is the name of the Amazon EKS cluster. K8s.Cluster is the name of the self-hosted Kubernetes cluster. K8s.Namespace is the name of the Kubernetes namespace in either Amazon EKS or Kubernetes clusters. K8s.Workload is the name of the Kubernetes workload in either Amazon EKS or Kubernetes clusters. K8s.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeMaps")]
    public IReadOnlyList<string>? AttributeMaps { get; init; }

    /// <summary>
    /// An array of structures that each contain information about one metric associated with this service.
    /// </summary>
    [JsonPropertyName("MetricReferences")]
    public required IReadOnlyList<MetricReference> MetricReferences
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of service groups that this service belongs to, based on the configured grouping attributes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceGroups")]
    public IReadOnlyList<ServiceGroup>? ServiceGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServiceSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KeyAttributes.ValueEquals(other.KeyAttributes)
            && AttributeMaps.ValueEquals(other.AttributeMaps)
            && MetricReferences.ValueEquals(other.MetricReferences)
            && ServiceGroups.ValueEquals(other.ServiceGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KeyAttributes);
        hash.AddValue(AttributeMaps);
        hash.AddValue(MetricReferences);
        hash.AddValue(ServiceGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
