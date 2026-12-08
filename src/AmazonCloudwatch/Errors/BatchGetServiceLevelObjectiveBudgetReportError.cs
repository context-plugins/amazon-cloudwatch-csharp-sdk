using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class BatchGetServiceLevelObjectiveBudgetReportError : ApiError
{
    private readonly Optional<ApplicationSignalsThrottlingException> _applicationSignalsThrottlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private BatchGetServiceLevelObjectiveBudgetReportError(Optional<ApplicationSignalsThrottlingException> applicationSignalsThrottlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _applicationSignalsThrottlingExceptionValue = applicationSignalsThrottlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static BatchGetServiceLevelObjectiveBudgetReportError AsApplicationSignalsThrottlingException(ApplicationSignalsThrottlingException value) =>
        new(Optional<ApplicationSignalsThrottlingException>.Some(value), default, default);

    private static BatchGetServiceLevelObjectiveBudgetReportError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, Optional<ValidationExceptionModel>.Some(value), default);

    private static BatchGetServiceLevelObjectiveBudgetReportError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value) =>
        _applicationSignalsThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApplicationSignalsThrottlingException, TResult> onApplicationSignalsThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApplicationSignalsThrottlingException(
                out var applicationSignalsThrottlingExceptionValue) => onApplicationSignalsThrottlingException(
                applicationSignalsThrottlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(BatchGetServiceLevelObjectiveBudgetReportError)} holds no value.")
        };

    public void Match(Action<ApplicationSignalsThrottlingException> onApplicationSignalsThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetApplicationSignalsThrottlingException(
            out var applicationSignalsThrottlingExceptionValue)) onApplicationSignalsThrottlingException(
            applicationSignalsThrottlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(BatchGetServiceLevelObjectiveBudgetReportError)} holds no value.");
    }

    private static Task<BatchGetServiceLevelObjectiveBudgetReportError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            429 => response.Json<ApplicationSignalsThrottlingException>().As(AsApplicationSignalsThrottlingException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchGetServiceLevelObjectiveBudgetReportError> Response { get; } = new(Create);
}
