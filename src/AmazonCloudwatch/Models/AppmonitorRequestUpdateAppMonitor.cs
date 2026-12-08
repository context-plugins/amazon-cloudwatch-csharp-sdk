using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record AppmonitorRequestUpdateAppMonitor
{
    /// <summary>
    /// The top-level internet domain name for which your application has administrative authority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// List the domain names for which your application has administrative authority. The UpdateAppMonitor allows either the domain or the domain list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainList")]
    public IReadOnlyList<string>? DomainList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppMonitorConfiguration")]
    public AppMonitorConfiguration? AppMonitorConfiguration { get; init; }

    /// <summary>
    /// Data collected by RUM is kept by RUM for 30 days and then deleted. This parameter specifies whether RUM sends a copy of this telemetry data to Amazon CloudWatch Logs in your account. This enables you to keep the telemetry data for more than 30 days, but it does incur Amazon CloudWatch Logs charges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CwLogEnabled")]
    public bool? CwLogEnabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEvents")]
    public CustomEvents? CustomEvents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeobfuscationConfiguration")]
    public DeobfuscationConfiguration? DeobfuscationConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppmonitorRequestUpdateAppMonitor? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Domain.ValueEquals(other.Domain)
            && DomainList.ValueEquals(other.DomainList)
            && AppMonitorConfiguration.ValueEquals(other.AppMonitorConfiguration)
            && CwLogEnabled.ValueEquals(other.CwLogEnabled)
            && CustomEvents.ValueEquals(other.CustomEvents)
            && DeobfuscationConfiguration.ValueEquals(other.DeobfuscationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Domain);
        hash.AddValue(DomainList);
        hash.AddValue(AppMonitorConfiguration);
        hash.AddValue(CwLogEnabled);
        hash.AddValue(CustomEvents);
        hash.AddValue(DeobfuscationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
