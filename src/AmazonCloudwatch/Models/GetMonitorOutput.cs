using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record GetMonitorOutput
{
    /// <summary>
    /// The name of the monitor.
    /// </summary>
    [JsonPropertyName("MonitorName")]
    public required string MonitorName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the monitor.
    /// </summary>
    [JsonPropertyName("MonitorArn")]
    public required string MonitorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The resources monitored by the monitor. Resources are listed by their Amazon Resource Names (ARNs).
    /// </summary>
    [JsonPropertyName("Resources")]
    public required IReadOnlyList<string> Resources
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of the monitor.
    /// </summary>
    [JsonPropertyName("Status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The time when the monitor was created.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required string CreatedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The last time that the monitor was modified.
    /// </summary>
    [JsonPropertyName("ModifiedAt")]
    public required string ModifiedAt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The health of the data processing for the monitor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessingStatus")]
    public string? ProcessingStatus { get; init; }

    /// <summary>
    /// Additional information about the health of the data processing for the monitor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessingStatusInfo")]
    public string? ProcessingStatusInfo { get; init; }

    /// <summary>
    /// The tags that have been added to monitor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The maximum number of city-networks to monitor for your resources. A city-network is the location (city) where clients access your application resources from and the ASN or network provider, such as an internet service provider (ISP), that clients access the resources through. This limit can help control billing costs. To learn more, see Choosing a city-network maximum value in the Amazon CloudWatch Internet Monitor section of the CloudWatch User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxCityNetworksToMonitor")]
    public int? MaxCityNetworksToMonitor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetMeasurementsLogDelivery")]
    public InternetMeasurementsLogDelivery? InternetMeasurementsLogDelivery { get; init; }

    /// <summary>
    /// The percentage of the internet-facing traffic for your application to monitor with this monitor. If you set a city-networks maximum, that limit overrides the traffic percentage that you set. To learn more, see Choosing an application traffic percentage to monitor in the Amazon CloudWatch Internet Monitor section of the CloudWatch User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficPercentageToMonitor")]
    public int? TrafficPercentageToMonitor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthEventsConfig")]
    public HealthEventsConfig? HealthEventsConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetMonitorOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MonitorName.ValueEquals(other.MonitorName)
            && MonitorArn.ValueEquals(other.MonitorArn)
            && Resources.ValueEquals(other.Resources)
            && Status.ValueEquals(other.Status)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && ModifiedAt.ValueEquals(other.ModifiedAt)
            && ProcessingStatus.ValueEquals(other.ProcessingStatus)
            && ProcessingStatusInfo.ValueEquals(other.ProcessingStatusInfo)
            && Tags.ValueEquals(other.Tags)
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
        hash.AddValue(MonitorName);
        hash.AddValue(MonitorArn);
        hash.AddValue(Resources);
        hash.AddValue(Status);
        hash.AddValue(CreatedAt);
        hash.AddValue(ModifiedAt);
        hash.AddValue(ProcessingStatus);
        hash.AddValue(ProcessingStatusInfo);
        hash.AddValue(Tags);
        hash.AddValue(MaxCityNetworksToMonitor);
        hash.AddValue(InternetMeasurementsLogDelivery);
        hash.AddValue(TrafficPercentageToMonitor);
        hash.AddValue(HealthEventsConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
