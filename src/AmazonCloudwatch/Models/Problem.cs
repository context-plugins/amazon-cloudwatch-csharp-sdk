using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models.Enums;

namespace AmazonCloudwatch.Models;

public record Problem
{
    /// <summary>
    /// The ID of the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Title")]
    public string? Title { get; init; }

    /// <summary>
    /// The short name of the problem associated with the SNS notification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShortName")]
    public string? ShortName { get; init; }

    /// <summary>
    /// A detailed analysis of the problem using machine learning.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Insights")]
    public string? Insights { get; init; }

    /// <summary>
    /// The status of the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonCloudWatchProblemApi? Status { get; init; }

    /// <summary>
    /// The resource affected by the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AffectedResource")]
    public string? AffectedResource { get; init; }

    /// <summary>
    /// The time when the problem started, in epoch seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The time when the problem ended, in epoch seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// A measure of the level of impact of the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SeverityLevel")]
    public SeverityLevel? SeverityLevel { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID for the owner of the resource group affected by the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The name of the resource group affected by the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceGroupName")]
    public string? ResourceGroupName { get; init; }

    /// <summary>
    /// Feedback provided by the user about the problem.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Feedback")]
    public IReadOnlyDictionary<string, Feedback>? Feedback
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The number of times that the same problem reoccurred after the first time it was resolved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringCount")]
    public int? RecurringCount { get; init; }

    /// <summary>
    /// The last time that the problem reoccurred after its last resolution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastRecurrenceTime")]
    public DateTimeOffset? LastRecurrenceTime { get; init; }

    /// <summary>
    /// Specifies whether or not you can view the problem. Updates to ignored problems do not generate notifications.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Visibility")]
    public Visibility? Visibility { get; init; }

    /// <summary>
    /// Specifies how the problem was resolved. If the value is AUTOMATIC, the system resolved the problem. If the value is MANUAL, the user resolved the problem. If the value is UNRESOLVED, then the problem is not resolved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResolutionMethod")]
    public ResolutionMethod? ResolutionMethod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Problem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Title.ValueEquals(other.Title)
            && ShortName.ValueEquals(other.ShortName)
            && Insights.ValueEquals(other.Insights)
            && Status.ValueEquals(other.Status)
            && AffectedResource.ValueEquals(other.AffectedResource)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && SeverityLevel.ValueEquals(other.SeverityLevel)
            && AccountId.ValueEquals(other.AccountId)
            && ResourceGroupName.ValueEquals(other.ResourceGroupName)
            && Feedback.ValueEquals(other.Feedback)
            && RecurringCount.ValueEquals(other.RecurringCount)
            && LastRecurrenceTime.ValueEquals(other.LastRecurrenceTime)
            && Visibility.ValueEquals(other.Visibility)
            && ResolutionMethod.ValueEquals(other.ResolutionMethod)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Title);
        hash.AddValue(ShortName);
        hash.AddValue(Insights);
        hash.AddValue(Status);
        hash.AddValue(AffectedResource);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(SeverityLevel);
        hash.AddValue(AccountId);
        hash.AddValue(ResourceGroupName);
        hash.AddValue(Feedback);
        hash.AddValue(RecurringCount);
        hash.AddValue(LastRecurrenceTime);
        hash.AddValue(Visibility);
        hash.AddValue(ResolutionMethod);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
