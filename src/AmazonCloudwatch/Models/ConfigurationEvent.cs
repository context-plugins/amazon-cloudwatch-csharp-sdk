using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ConfigurationEvent
{
    /// <summary>
    /// The name of the resource group of the application to which the configuration event belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceGroupName")]
    public string? ResourceGroupName { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID for the owner of the application to which the configuration event belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The resource monitored by Application Insights.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonitoredResourceARN")]
    public string? MonitoredResourceArn { get; init; }

    /// <summary>
    /// The status of the configuration update event. Possible values include INFO, WARN, and ERROR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventStatus")]
    public EventStatus? EventStatus { get; init; }

    /// <summary>
    /// The resource type that Application Insights attempted to configure, for example, CLOUDWATCH_ALARM.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventResourceType")]
    public EventResourceType? EventResourceType { get; init; }

    /// <summary>
    /// The timestamp of the event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventTime")]
    public DateTimeOffset? EventTime { get; init; }

    /// <summary>
    /// The details of the event in plain text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventDetail")]
    public string? EventDetail { get; init; }

    /// <summary>
    /// The name of the resource Application Insights attempted to configure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventResourceName")]
    public string? EventResourceName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
