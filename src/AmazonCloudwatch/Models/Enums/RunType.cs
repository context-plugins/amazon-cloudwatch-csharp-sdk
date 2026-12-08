using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// When you provide RunType=CANARY_RUN and dryRunId, you will get an exception When a value is not provided for RunType, the default value is CANARY_RUN When CANARY_RUN is provided, all canary runs excluding dry runs are returned When DRY_RUN is provided, all dry runs excluding canary runs are returned
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RunType>))]
public sealed class RunType : OpenStringEnum<RunType>
{
    private RunType(string value) : base(value)
    {
    }

    public static readonly RunType CanaryRun = new("CANARY_RUN");

    public static readonly RunType DryRun = new("DRY_RUN");

    public TResult Match<TResult>(Func<TResult> onCanaryRun, Func<TResult> onDryRun, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CanaryRun => onCanaryRun(),
            _ when this == DryRun => onDryRun(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanaryRun, Action onDryRun, Action<string> otherwise)
    {
        if (this == CanaryRun) onCanaryRun();
        else if (this == DryRun) onDryRun();
        else otherwise(Value);
    }
}
