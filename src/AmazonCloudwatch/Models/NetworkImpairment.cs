using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record NetworkImpairment
{
    /// <summary>
    /// The networks that could be impacted by a network impairment event.
    /// </summary>
    [JsonPropertyName("Networks")]
    public required IReadOnlyList<Network> Networks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The combination of the Autonomous System Number (ASN) of the network and the name of the network.
    /// </summary>
    [JsonPropertyName("AsPath")]
    public required IReadOnlyList<Network> AsPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of network impairment.
    /// </summary>
    [JsonPropertyName("NetworkEventType")]
    public required string NetworkEventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NetworkImpairment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Networks.ValueEquals(other.Networks)
            && AsPath.ValueEquals(other.AsPath)
            && NetworkEventType.ValueEquals(other.NetworkEventType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Networks);
        hash.AddValue(AsPath);
        hash.AddValue(NetworkEventType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
