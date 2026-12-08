using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ImpactedLocation
{
    /// <summary>
    /// The name of the internet service provider (ISP) or network (ASN).
    /// </summary>
    [JsonPropertyName("ASName")]
    public required string AsName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Autonomous System Number (ASN) of the network at an impacted location.
    /// </summary>
    [JsonPropertyName("ASNumber")]
    public required int AsNumber { get; init; }

    /// <summary>
    /// The name of the country where the health event is located.
    /// </summary>
    [JsonPropertyName("Country")]
    public required string Country
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The subdivision location where the health event is located. The subdivision usually maps to states in most countries (including the United States). For United Kingdom, it maps to a country (England, Scotland, Wales) or province (Northern Ireland).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Subdivision")]
    public string? Subdivision { get; init; }

    /// <summary>
    /// The metro area where the health event is located. Metro indicates a metropolitan region in the United States, such as the region around New York City. In non-US countries, this is a second-level subdivision. For example, in the United Kingdom, it could be a county, a London borough, a unitary authority, council area, and so on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Metro")]
    public string? Metro { get; init; }

    /// <summary>
    /// The name of the city where the health event is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("City")]
    public string? City { get; init; }

    /// <summary>
    /// The latitude where the health event is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Latitude")]
    public double? Latitude { get; init; }

    /// <summary>
    /// The longitude where the health event is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Longitude")]
    public double? Longitude { get; init; }

    /// <summary>
    /// The country code where the health event is located. The ISO 3166-2 codes for the country is provided, when available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CountryCode")]
    public string? CountryCode { get; init; }

    /// <summary>
    /// The subdivision code where the health event is located. The ISO 3166-2 codes for country subdivisions is provided, when available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubdivisionCode")]
    public string? SubdivisionCode { get; init; }

    /// <summary>
    /// The service location where the health event is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceLocation")]
    public string? ServiceLocation { get; init; }

    /// <summary>
    /// The status of the health event at an impacted location.
    /// </summary>
    [JsonPropertyName("Status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CausedBy")]
    public NetworkImpairment? CausedBy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InternetHealth")]
    public InternetHealth? InternetHealth { get; init; }

    /// <summary>
    /// The IPv4 prefixes at the client location that was impacted by the health event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4Prefixes")]
    public IReadOnlyList<string>? Ipv4Prefixes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImpactedLocation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AsName.ValueEquals(other.AsName)
            && AsNumber.ValueEquals(other.AsNumber)
            && Country.ValueEquals(other.Country)
            && Subdivision.ValueEquals(other.Subdivision)
            && Metro.ValueEquals(other.Metro)
            && City.ValueEquals(other.City)
            && Latitude.ValueEquals(other.Latitude)
            && Longitude.ValueEquals(other.Longitude)
            && CountryCode.ValueEquals(other.CountryCode)
            && SubdivisionCode.ValueEquals(other.SubdivisionCode)
            && ServiceLocation.ValueEquals(other.ServiceLocation)
            && Status.ValueEquals(other.Status)
            && CausedBy.ValueEquals(other.CausedBy)
            && InternetHealth.ValueEquals(other.InternetHealth)
            && Ipv4Prefixes.ValueEquals(other.Ipv4Prefixes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AsName);
        hash.AddValue(AsNumber);
        hash.AddValue(Country);
        hash.AddValue(Subdivision);
        hash.AddValue(Metro);
        hash.AddValue(City);
        hash.AddValue(Latitude);
        hash.AddValue(Longitude);
        hash.AddValue(CountryCode);
        hash.AddValue(SubdivisionCode);
        hash.AddValue(ServiceLocation);
        hash.AddValue(Status);
        hash.AddValue(CausedBy);
        hash.AddValue(InternetHealth);
        hash.AddValue(Ipv4Prefixes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
