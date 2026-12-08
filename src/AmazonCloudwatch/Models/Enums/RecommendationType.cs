using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The recommended configuration type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RecommendationType>))]
public sealed class RecommendationType : OpenStringEnum<RecommendationType>
{
    private RecommendationType(string value) : base(value)
    {
    }

    public static readonly RecommendationType InfraOnly = new("INFRA_ONLY");

    public static readonly RecommendationType WorkloadOnly = new("WORKLOAD_ONLY");

    public static readonly RecommendationType All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onInfraOnly,
        Func<TResult> onWorkloadOnly,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InfraOnly => onInfraOnly(),
            _ when this == WorkloadOnly => onWorkloadOnly(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onInfraOnly, Action onWorkloadOnly, Action onAll, Action<string> otherwise)
    {
        if (this == InfraOnly) onInfraOnly();
        else if (this == WorkloadOnly) onWorkloadOnly();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
