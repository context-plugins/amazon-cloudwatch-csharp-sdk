using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record AppmonitorRequest
{
    /// <summary>
    /// A name for the app monitor.
    /// </summary>
    [JsonPropertyName("Name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The top-level internet domain name for which your application has administrative authority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// List the domain names for which your application has administrative authority. The CreateAppMonitor requires either the domain or the domain list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainList")]
    public IReadOnlyList<string>? DomainList { get; init; }

    /// <summary>
    /// Assigns one or more tags (key-value pairs) to the app monitor. Tags can help you organize and categorize your resources. You can also use them to scope user permissions by granting a user permission to access or change only resources with certain tag values. Tags don't have any semantic meaning to Amazon Web Services and are interpreted strictly as strings of characters. You can associate as many as 50 tags with an app monitor. For more information, see Tagging Amazon Web Services resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppMonitorConfiguration")]
    public AppMonitorConfiguration? AppMonitorConfiguration { get; init; }

    /// <summary>
    /// Data collected by RUM is kept by RUM for 30 days and then deleted. This parameter specifies whether RUM sends a copy of this telemetry data to Amazon CloudWatch Logs in your account. This enables you to keep the telemetry data for more than 30 days, but it does incur Amazon CloudWatch Logs charges. If you omit this parameter, the default is false.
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

    /// <summary>
    /// The platform type for the app monitor. Valid values are Web for web applications, Android for Android applications, and iOS for IOS applications. If you omit this parameter, the default is Web.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Platform")]
    public string? Platform { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppmonitorRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Domain.ValueEquals(other.Domain)
            && DomainList.ValueEquals(other.DomainList)
            && Tags.ValueEquals(other.Tags)
            && AppMonitorConfiguration.ValueEquals(other.AppMonitorConfiguration)
            && CwLogEnabled.ValueEquals(other.CwLogEnabled)
            && CustomEvents.ValueEquals(other.CustomEvents)
            && DeobfuscationConfiguration.ValueEquals(other.DeobfuscationConfiguration)
            && Platform.ValueEquals(other.Platform)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Domain);
        hash.AddValue(DomainList);
        hash.AddValue(Tags);
        hash.AddValue(AppMonitorConfiguration);
        hash.AddValue(CwLogEnabled);
        hash.AddValue(CustomEvents);
        hash.AddValue(DeobfuscationConfiguration);
        hash.AddValue(Platform);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
