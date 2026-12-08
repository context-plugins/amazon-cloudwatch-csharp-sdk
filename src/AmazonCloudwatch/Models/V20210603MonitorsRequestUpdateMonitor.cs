using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record V20210603MonitorsRequestUpdateMonitor
{
    /// <summary>
    /// The resources to include in a monitor, which you provide as a set of Amazon Resource Names (ARNs). Resources can be VPCs, NLBs, Amazon CloudFront distributions, or Amazon WorkSpaces directories. You can add a combination of VPCs and CloudFront distributions, or you can add WorkSpaces directories, or you can add NLBs. You can't add NLBs or WorkSpaces directories together with any other resources. If you add only Amazon Virtual Private Clouds resources, at least one VPC must have an Internet Gateway attached to it, to make sure that it has internet connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcesToAdd")]
    public IReadOnlyList<string>? ResourcesToAdd { get; init; }

    /// <summary>
    /// The resources to remove from a monitor, which you provide as a set of Amazon Resource Names (ARNs).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourcesToRemove")]
    public IReadOnlyList<string>? ResourcesToRemove { get; init; }

    /// <summary>
    /// The status for a monitor. The accepted values for Status with the UpdateMonitor API call are the following: ACTIVE and INACTIVE. The following values are not accepted: PENDING, and ERROR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// A unique, case-sensitive string of up to 64 ASCII characters that you specify to make an idempotent API request. You should not reuse the same client token for other API requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The maximum number of city-networks to monitor for your application. A city-network is the location (city) where clients access your application resources from and the ASN or network provider, such as an internet service provider (ISP), that clients access the resources through. Setting this limit can help control billing costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCityNetworksToMonitor")]
    public int? MaxCityNetworksToMonitor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetMeasurementsLogDelivery")]
    public InternetMeasurementsLogDelivery? InternetMeasurementsLogDelivery { get; init; }

    /// <summary>
    /// The percentage of the internet-facing traffic for your application that you want to monitor with this monitor. If you set a city-networks maximum, that limit overrides the traffic percentage that you set. To learn more, see Choosing an application traffic percentage to monitor in the Amazon CloudWatch Internet Monitor section of the CloudWatch User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficPercentageToMonitor")]
    public int? TrafficPercentageToMonitor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthEventsConfig")]
    public HealthEventsConfig? HealthEventsConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V20210603MonitorsRequestUpdateMonitor? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourcesToAdd.ValueEquals(other.ResourcesToAdd)
            && ResourcesToRemove.ValueEquals(other.ResourcesToRemove)
            && Status.ValueEquals(other.Status)
            && ClientToken.ValueEquals(other.ClientToken)
            && MaxCityNetworksToMonitor.ValueEquals(other.MaxCityNetworksToMonitor)
            && InternetMeasurementsLogDelivery.ValueEquals(other.InternetMeasurementsLogDelivery)
            && TrafficPercentageToMonitor.ValueEquals(other.TrafficPercentageToMonitor)
            && HealthEventsConfig.ValueEquals(other.HealthEventsConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourcesToAdd);
        hash.AddValue(ResourcesToRemove);
        hash.AddValue(Status);
        hash.AddValue(ClientToken);
        hash.AddValue(MaxCityNetworksToMonitor);
        hash.AddValue(InternetMeasurementsLogDelivery);
        hash.AddValue(TrafficPercentageToMonitor);
        hash.AddValue(HealthEventsConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
