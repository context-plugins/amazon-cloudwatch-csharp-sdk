using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class CreateInstrumentationConfigurationError : ApiError
{
    private readonly Optional<ApplicationSignalsConflictException> _applicationSignalsConflictExceptionValue;

    private readonly Optional<ApplicationSignalsServiceQuotaExceededException> _applicationSignalsServiceQuotaExceededExceptionValue;

    private readonly Optional<ApplicationSignalsThrottlingException> _applicationSignalsThrottlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private CreateInstrumentationConfigurationError(Optional<ApplicationSignalsConflictException> applicationSignalsConflictExceptionValue,
        Optional<ApplicationSignalsServiceQuotaExceededException> applicationSignalsServiceQuotaExceededExceptionValue,
        Optional<ApplicationSignalsThrottlingException> applicationSignalsThrottlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _applicationSignalsConflictExceptionValue = applicationSignalsConflictExceptionValue;
        _applicationSignalsServiceQuotaExceededExceptionValue = applicationSignalsServiceQuotaExceededExceptionValue;
        _applicationSignalsThrottlingExceptionValue = applicationSignalsThrottlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static CreateInstrumentationConfigurationError AsApplicationSignalsConflictException(ApplicationSignalsConflictException value) =>
        new(Optional<ApplicationSignalsConflictException>.Some(value), default, default, default, default);

    private static CreateInstrumentationConfigurationError AsApplicationSignalsServiceQuotaExceededException(ApplicationSignalsServiceQuotaExceededException value) =>
        new(default, Optional<ApplicationSignalsServiceQuotaExceededException>.Some(value), default, default, default);

    private static CreateInstrumentationConfigurationError AsApplicationSignalsThrottlingException(ApplicationSignalsThrottlingException value) =>
        new(default, default, Optional<ApplicationSignalsThrottlingException>.Some(value), default, default);

    private static CreateInstrumentationConfigurationError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static CreateInstrumentationConfigurationError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApplicationSignalsConflictException([NotNullWhen(true)] out ApplicationSignalsConflictException? value) =>
        _applicationSignalsConflictExceptionValue.TryGetValue(out value);

    public bool TryGetApplicationSignalsServiceQuotaExceededException([NotNullWhen(true)] out ApplicationSignalsServiceQuotaExceededException? value) =>
        _applicationSignalsServiceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value) =>
        _applicationSignalsThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApplicationSignalsConflictException, TResult> onApplicationSignalsConflictException,
        Func<ApplicationSignalsServiceQuotaExceededException, TResult> onApplicationSignalsServiceQuotaExceededException,
        Func<ApplicationSignalsThrottlingException, TResult> onApplicationSignalsThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApplicationSignalsConflictException(
                out var applicationSignalsConflictExceptionValue) => onApplicationSignalsConflictException(
                applicationSignalsConflictExceptionValue),
            _ when TryGetApplicationSignalsServiceQuotaExceededException(
                out var applicationSignalsServiceQuotaExceededExceptionValue) => onApplicationSignalsServiceQuotaExceededException(
                applicationSignalsServiceQuotaExceededExceptionValue),
            _ when TryGetApplicationSignalsThrottlingException(
                out var applicationSignalsThrottlingExceptionValue) => onApplicationSignalsThrottlingException(
                applicationSignalsThrottlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(CreateInstrumentationConfigurationError)} holds no value.")
        };

    public void Match(Action<ApplicationSignalsConflictException> onApplicationSignalsConflictException,
        Action<ApplicationSignalsServiceQuotaExceededException> onApplicationSignalsServiceQuotaExceededException,
        Action<ApplicationSignalsThrottlingException> onApplicationSignalsThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetApplicationSignalsConflictException(
            out var applicationSignalsConflictExceptionValue)) onApplicationSignalsConflictException(
            applicationSignalsConflictExceptionValue);
        else if (TryGetApplicationSignalsServiceQuotaExceededException(
            out var applicationSignalsServiceQuotaExceededExceptionValue)) onApplicationSignalsServiceQuotaExceededException(
            applicationSignalsServiceQuotaExceededExceptionValue);
        else if (TryGetApplicationSignalsThrottlingException(
            out var applicationSignalsThrottlingExceptionValue)) onApplicationSignalsThrottlingException(
            applicationSignalsThrottlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateInstrumentationConfigurationError)} holds no value.");
    }

    private static Task<CreateInstrumentationConfigurationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            402 => response.Json<ApplicationSignalsServiceQuotaExceededException>().As(
                AsApplicationSignalsServiceQuotaExceededException),
            409 => response.Json<ApplicationSignalsConflictException>().As(AsApplicationSignalsConflictException),
            429 => response.Json<ApplicationSignalsThrottlingException>().As(AsApplicationSignalsThrottlingException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateInstrumentationConfigurationError> Response { get; } = new(Create);
}
