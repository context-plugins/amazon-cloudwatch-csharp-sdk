using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Extensions;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Models;

public record PutInsightRuleInput
{
    /// <summary>
    /// A unique name for the rule.
    /// </summary>
    [JsonPropertyName("RuleName")]
    public required string RuleName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state of the rule. Valid values are ENABLED and DISABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RuleState")]
    public string? RuleState { get; init; }

    /// <summary>
    /// The definition of the rule, as a JSON object. For details on the valid syntax, see Contributor Insights Rule Syntax.
    /// </summary>
    [JsonPropertyName("RuleDefinition")]
    public required string RuleDefinition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of key-value pairs to associate with the Contributor Insights rule. You can associate as many as 50 tags with a rule. Tags can help you organize and categorize your resources. You can also use them to scope user permissions, by granting a user permission to access or change only the resources that have certain tag values. To be able to associate tags with a rule, you must have the cloudwatch:TagResource permission in addition to the cloudwatch:PutInsightRule permission. If you are using this operation to update an existing Contributor Insights rule, any tags you specify in this paramete
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Specify true to have this rule evaluate log events after they have been transformed by Log transformation. If you specify true, then the log events in log groups that have transformers will be evaluated by Contributor Insights after being transformed. Log groups that don't have transformers will still have their original log events evaluated by Contributor Insights. The default is false If a log group has a transformer, and transformation fails for some log events, those log events won't be evaluated by Contributor Insights. For information about investigating log transformation failures, see
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplyOnTransformedLogs")]
    public bool? ApplyOnTransformedLogs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutInsightRuleInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleName.ValueEquals(other.RuleName)
            && RuleState.ValueEquals(other.RuleState)
            && RuleDefinition.ValueEquals(other.RuleDefinition)
            && Tags.ValueEquals(other.Tags)
            && ApplyOnTransformedLogs.ValueEquals(other.ApplyOnTransformedLogs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleName);
        hash.AddValue(RuleState);
        hash.AddValue(RuleDefinition);
        hash.AddValue(Tags);
        hash.AddValue(ApplyOnTransformedLogs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
