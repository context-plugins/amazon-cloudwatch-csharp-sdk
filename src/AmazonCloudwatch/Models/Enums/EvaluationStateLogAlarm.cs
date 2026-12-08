using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// If the value of this field is EVALUATION_ERROR, it indicates configuration errors in the alarm setup that require review and correction. Refer to the StateReason field of the alarm for more details. If the value of this field is EVALUATION_FAILURE, it indicates temporary CloudWatch issues. We recommend manual monitoring until the issue is resolved. If the value of this field is PARTIAL_DATA, it indicates that the query returned the maximum 500 contributor groups but more matched. The alarm evaluates the available contributors, but results might be incomplete.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluationStateLogAlarm>))]
public sealed class EvaluationStateLogAlarm : OpenStringEnum<EvaluationStateLogAlarm>
{
    private EvaluationStateLogAlarm(string value) : base(value)
    {
    }

    public static readonly EvaluationStateLogAlarm PartialData = new("PARTIAL_DATA");

    public static readonly EvaluationStateLogAlarm EvaluationFailure = new("EVALUATION_FAILURE");

    public static readonly EvaluationStateLogAlarm EvaluationError = new("EVALUATION_ERROR");

    public TResult Match<TResult>(Func<TResult> onPartialData,
        Func<TResult> onEvaluationFailure,
        Func<TResult> onEvaluationError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PartialData => onPartialData(),
            _ when this == EvaluationFailure => onEvaluationFailure(),
            _ when this == EvaluationError => onEvaluationError(),
            _ => otherwise(Value)
        };

    public void Match(Action onPartialData,
        Action onEvaluationFailure,
        Action onEvaluationError,
        Action<string> otherwise)
    {
        if (this == PartialData) onPartialData();
        else if (this == EvaluationFailure) onEvaluationFailure();
        else if (this == EvaluationError) onEvaluationError();
        else otherwise(Value);
    }
}
