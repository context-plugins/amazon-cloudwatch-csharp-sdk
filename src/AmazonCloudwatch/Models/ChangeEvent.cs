using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record ChangeEvent
{
    /// <summary>
    /// The timestamp when this change event occurred. When used in a raw HTTP Query API, it is formatted as epoch time in seconds.
    /// </summary>
    [JsonPropertyName("Timestamp")]
    public required string Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID where this change event occurred.
    /// </summary>
    [JsonPropertyName("AccountId")]
    public required string AccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services region where this change event occurred.
    /// </summary>
    [JsonPropertyName("Region")]
    public required string Region
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The entity (service or resource) that was affected by this change event, including its key attributes. This is a string-to-string map. It can include the following fields. Type designates the type of object this is. ResourceType specifies the type of the resource. This field is used only when the value of the Type field is Resource or AWS::Resource. Name specifies the name of the object. This is used only if the value of the Type field is Service, RemoteService, or AWS::Service. Identifier identifies the resource objects of this resource. This is used only if the value of the Type field is Res
    /// </summary>
    [JsonPropertyName("Entity")]
    public required IReadOnlyDictionary<string, string> Entity
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// The type of change event that occurred, such as DEPLOYMENT.
    /// </summary>
    [JsonPropertyName("ChangeEventType")]
    public required ChangeEventType ChangeEventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for this change event. For CloudTrail-based events, this is the CloudTrail event id. For other events, this will be Unknown.
    /// </summary>
    [JsonPropertyName("EventId")]
    public required string EventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the user who initiated this change event, if available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserName")]
    public string? UserName { get; init; }

    /// <summary>
    /// The name or description of this change event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventName")]
    public string? EventName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ChangeEvent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Timestamp.ValueEquals(other.Timestamp)
            && AccountId.ValueEquals(other.AccountId)
            && Region.ValueEquals(other.Region)
            && Entity.ValueEquals(other.Entity)
            && ChangeEventType.ValueEquals(other.ChangeEventType)
            && EventId.ValueEquals(other.EventId)
            && UserName.ValueEquals(other.UserName)
            && EventName.ValueEquals(other.EventName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Timestamp);
        hash.AddValue(AccountId);
        hash.AddValue(Region);
        hash.AddValue(Entity);
        hash.AddValue(ChangeEventType);
        hash.AddValue(EventId);
        hash.AddValue(UserName);
        hash.AddValue(EventName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
