using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record ClientLocation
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
    /// The name of the country where the internet event is located.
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
    /// The name of the city where the internet event is located.
    /// </summary>
    [JsonPropertyName("City")]
    public required string City
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The latitude where the internet event is located.
    /// </summary>
    [JsonPropertyName("Latitude")]
    public required double Latitude { get; init; }

    /// <summary>
    /// The longitude where the internet event is located.
    /// </summary>
    [JsonPropertyName("Longitude")]
    public required double Longitude { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
