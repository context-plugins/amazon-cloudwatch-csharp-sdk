using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// If this value is CANARY_FAILURE, either the canary script failed or Synthetics ran into a fatal error when running the canary. For example, a canary timeout misconfiguration setting can cause the canary to timeout before Synthetics can evaluate its status. If this value is EXECUTION_FAILURE, a non-critical failure occurred such as failing to save generated debug artifacts (for example, screenshots or har files). If both types of failures occurred, the CANARY_FAILURE takes precedence. To understand the exact error, use the StateReason API.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateReasonCodeCanaryRunStatus>))]
public sealed class StateReasonCodeCanaryRunStatus : OpenStringEnum<StateReasonCodeCanaryRunStatus>
{
    private StateReasonCodeCanaryRunStatus(string value) : base(value)
    {
    }

    public static readonly StateReasonCodeCanaryRunStatus CanaryFailure = new("CANARY_FAILURE");

    public static readonly StateReasonCodeCanaryRunStatus ExecutionFailure = new("EXECUTION_FAILURE");

    public TResult Match<TResult>(Func<TResult> onCanaryFailure,
        Func<TResult> onExecutionFailure,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CanaryFailure => onCanaryFailure(),
            _ when this == ExecutionFailure => onExecutionFailure(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanaryFailure, Action onExecutionFailure, Action<string> otherwise)
    {
        if (this == CanaryFailure) onCanaryFailure();
        else if (this == ExecutionFailure) onExecutionFailure();
        else otherwise(Value);
    }
}
