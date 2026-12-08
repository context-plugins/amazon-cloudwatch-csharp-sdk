using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of policy that you're creating or updating.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyTypePutAccountPolicyRequest>))]
public sealed class PolicyTypePutAccountPolicyRequest : OpenStringEnum<PolicyTypePutAccountPolicyRequest>
{
    private PolicyTypePutAccountPolicyRequest(string value) : base(value)
    {
    }

    public static readonly PolicyTypePutAccountPolicyRequest DataProtectionPolicy = new("DATA_PROTECTION_POLICY");

    public static readonly PolicyTypePutAccountPolicyRequest SubscriptionFilterPolicy = new(
        "SUBSCRIPTION_FILTER_POLICY");

    public static readonly PolicyTypePutAccountPolicyRequest FieldIndexPolicy = new("FIELD_INDEX_POLICY");

    public static readonly PolicyTypePutAccountPolicyRequest TransformerPolicy = new("TRANSFORMER_POLICY");

    public static readonly PolicyTypePutAccountPolicyRequest MetricExtractionPolicy = new("METRIC_EXTRACTION_POLICY");

    public static readonly PolicyTypePutAccountPolicyRequest RetentionPolicy = new("RETENTION_POLICY");

    public TResult Match<TResult>(Func<TResult> onDataProtectionPolicy,
        Func<TResult> onSubscriptionFilterPolicy,
        Func<TResult> onFieldIndexPolicy,
        Func<TResult> onTransformerPolicy,
        Func<TResult> onMetricExtractionPolicy,
        Func<TResult> onRetentionPolicy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DataProtectionPolicy => onDataProtectionPolicy(),
            _ when this == SubscriptionFilterPolicy => onSubscriptionFilterPolicy(),
            _ when this == FieldIndexPolicy => onFieldIndexPolicy(),
            _ when this == TransformerPolicy => onTransformerPolicy(),
            _ when this == MetricExtractionPolicy => onMetricExtractionPolicy(),
            _ when this == RetentionPolicy => onRetentionPolicy(),
            _ => otherwise(Value)
        };

    public void Match(Action onDataProtectionPolicy,
        Action onSubscriptionFilterPolicy,
        Action onFieldIndexPolicy,
        Action onTransformerPolicy,
        Action onMetricExtractionPolicy,
        Action onRetentionPolicy,
        Action<string> otherwise)
    {
        if (this == DataProtectionPolicy) onDataProtectionPolicy();
        else if (this == SubscriptionFilterPolicy) onSubscriptionFilterPolicy();
        else if (this == FieldIndexPolicy) onFieldIndexPolicy();
        else if (this == TransformerPolicy) onTransformerPolicy();
        else if (this == MetricExtractionPolicy) onMetricExtractionPolicy();
        else if (this == RetentionPolicy) onRetentionPolicy();
        else otherwise(Value);
    }
}
