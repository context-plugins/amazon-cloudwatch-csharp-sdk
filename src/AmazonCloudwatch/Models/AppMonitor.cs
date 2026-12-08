using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record AppMonitor
{
    /// <summary>
    /// The name of the app monitor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The top-level internet domain name for which your application has administrative authority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Domain")]
    public string? Domain { get; init; }

    /// <summary>
    /// List the domain names for which your application has administrative authority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainList")]
    public IReadOnlyList<string>? DomainList { get; init; }

    /// <summary>
    /// The unique ID of this app monitor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The date and time that this app monitor was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Created")]
    public string? Created { get; init; }

    /// <summary>
    /// The date and time of the most recent changes to this app monitor's configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModified")]
    public string? LastModified { get; init; }

    /// <summary>
    /// The list of tag keys and values associated with this app monitor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The current state of the app monitor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public string? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppMonitorConfiguration")]
    public AppMonitorConfiguration? AppMonitorConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataStorage")]
    public DataStorage? DataStorage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomEvents")]
    public CustomEvents? CustomEvents { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeobfuscationConfiguration")]
    public DeobfuscationConfiguration? DeobfuscationConfiguration { get; init; }

    /// <summary>
    /// The platform type for this app monitor. Valid values are Web for web applications , Android for Android applications, and iOS for IOS applications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Platform")]
    public string? Platform { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AppMonitor? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Domain.ValueEquals(other.Domain)
            && DomainList.ValueEquals(other.DomainList)
            && Id.ValueEquals(other.Id)
            && Created.ValueEquals(other.Created)
            && LastModified.ValueEquals(other.LastModified)
            && Tags.ValueEquals(other.Tags)
            && State.ValueEquals(other.State)
            && AppMonitorConfiguration.ValueEquals(other.AppMonitorConfiguration)
            && DataStorage.ValueEquals(other.DataStorage)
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
        hash.AddValue(Id);
        hash.AddValue(Created);
        hash.AddValue(LastModified);
        hash.AddValue(Tags);
        hash.AddValue(State);
        hash.AddValue(AppMonitorConfiguration);
        hash.AddValue(DataStorage);
        hash.AddValue(CustomEvents);
        hash.AddValue(DeobfuscationConfiguration);
        hash.AddValue(Platform);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
