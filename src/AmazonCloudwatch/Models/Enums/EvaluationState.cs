using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// If the value of this field is PARTIAL_DATA, it indicates that not all the available data was able to be retrieved due to quota limitations. For more information, see Create alarms on Metrics Insights queries. If the value of this field is EVALUATION_ERROR, it indicates configuration errors in alarm setup that require review and correction. Refer to StateReason field of the alarm for more details. If the value of this field is EVALUATION_FAILURE, it indicates temporary CloudWatch issues. We recommend manual monitoring until the issue is resolved
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EvaluationState>))]
public sealed class EvaluationState : OpenStringEnum<EvaluationState>
{
    private EvaluationState(string value) : base(value)
    {
    }

    public static readonly EvaluationState PartialData = new("PARTIAL_DATA");

    public static readonly EvaluationState EvaluationFailure = new("EVALUATION_FAILURE");

    public static readonly EvaluationState EvaluationError = new("EVALUATION_ERROR");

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
