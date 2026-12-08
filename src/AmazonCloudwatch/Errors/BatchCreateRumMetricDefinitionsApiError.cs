using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class BatchCreateRumMetricDefinitionsApiError : ApiError
{
    private readonly Optional<RumAccessDeniedException> _rumAccessDeniedExceptionValue;

    private readonly Optional<RumConflictException> _rumConflictExceptionValue;

    private readonly Optional<RumInternalServerException> _rumInternalServerExceptionValue;

    private readonly Optional<RumResourceNotFoundException> _rumResourceNotFoundExceptionValue;

    private readonly Optional<RumServiceQuotaExceededException> _rumServiceQuotaExceededExceptionValue;

    private readonly Optional<RumValidationException> _rumValidationExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private BatchCreateRumMetricDefinitionsApiError(Optional<RumAccessDeniedException> rumAccessDeniedExceptionValue,
        Optional<RumConflictException> rumConflictExceptionValue,
        Optional<RumInternalServerException> rumInternalServerExceptionValue,
        Optional<RumResourceNotFoundException> rumResourceNotFoundExceptionValue,
        Optional<RumServiceQuotaExceededException> rumServiceQuotaExceededExceptionValue,
        Optional<RumValidationException> rumValidationExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _rumAccessDeniedExceptionValue = rumAccessDeniedExceptionValue;
        _rumConflictExceptionValue = rumConflictExceptionValue;
        _rumInternalServerExceptionValue = rumInternalServerExceptionValue;
        _rumResourceNotFoundExceptionValue = rumResourceNotFoundExceptionValue;
        _rumServiceQuotaExceededExceptionValue = rumServiceQuotaExceededExceptionValue;
        _rumValidationExceptionValue = rumValidationExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static BatchCreateRumMetricDefinitionsApiError AsRumAccessDeniedException(RumAccessDeniedException value) =>
        new(
            Optional<RumAccessDeniedException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static BatchCreateRumMetricDefinitionsApiError AsRumConflictException(RumConflictException value) =>
        new(default, Optional<RumConflictException>.Some(value), default, default, default, default, default, default);

    private static BatchCreateRumMetricDefinitionsApiError AsRumInternalServerException(RumInternalServerException value) =>
        new(
            default,
            default,
            Optional<RumInternalServerException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static BatchCreateRumMetricDefinitionsApiError AsRumResourceNotFoundException(RumResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            Optional<RumResourceNotFoundException>.Some(value),
            default,
            default,
            default,
            default);

    private static BatchCreateRumMetricDefinitionsApiError AsRumServiceQuotaExceededException(RumServiceQuotaExceededException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<RumServiceQuotaExceededException>.Some(value),
            default,
            default,
            default);

    private static BatchCreateRumMetricDefinitionsApiError AsRumValidationException(RumValidationException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<RumValidationException>.Some(value),
            default,
            default);

    private static BatchCreateRumMetricDefinitionsApiError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static BatchCreateRumMetricDefinitionsApiError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value) =>
        _rumAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value) =>
        _rumConflictExceptionValue.TryGetValue(out value);

    public bool TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value) =>
        _rumInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value) =>
        _rumResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetRumServiceQuotaExceededException([NotNullWhen(true)] out RumServiceQuotaExceededException? value) =>
        _rumServiceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value) =>
        _rumValidationExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RumAccessDeniedException, TResult> onRumAccessDeniedException,
        Func<RumConflictException, TResult> onRumConflictException,
        Func<RumInternalServerException, TResult> onRumInternalServerException,
        Func<RumResourceNotFoundException, TResult> onRumResourceNotFoundException,
        Func<RumServiceQuotaExceededException, TResult> onRumServiceQuotaExceededException,
        Func<RumValidationException, TResult> onRumValidationException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetRumAccessDeniedException(out var rumAccessDeniedExceptionValue) => onRumAccessDeniedException(
                rumAccessDeniedExceptionValue),
            _ when TryGetRumConflictException(out var rumConflictExceptionValue) => onRumConflictException(
                rumConflictExceptionValue),
            _ when TryGetRumInternalServerException(
                out var rumInternalServerExceptionValue) => onRumInternalServerException(
                rumInternalServerExceptionValue),
            _ when TryGetRumResourceNotFoundException(
                out var rumResourceNotFoundExceptionValue) => onRumResourceNotFoundException(
                rumResourceNotFoundExceptionValue),
            _ when TryGetRumServiceQuotaExceededException(
                out var rumServiceQuotaExceededExceptionValue) => onRumServiceQuotaExceededException(
                rumServiceQuotaExceededExceptionValue),
            _ when TryGetRumValidationException(out var rumValidationExceptionValue) => onRumValidationException(
                rumValidationExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(BatchCreateRumMetricDefinitionsApiError)} holds no value.")
        };

    public void Match(Action<RumAccessDeniedException> onRumAccessDeniedException,
        Action<RumConflictException> onRumConflictException,
        Action<RumInternalServerException> onRumInternalServerException,
        Action<RumResourceNotFoundException> onRumResourceNotFoundException,
        Action<RumServiceQuotaExceededException> onRumServiceQuotaExceededException,
        Action<RumValidationException> onRumValidationException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetRumAccessDeniedException(out var rumAccessDeniedExceptionValue)) onRumAccessDeniedException(
            rumAccessDeniedExceptionValue);
        else if (TryGetRumConflictException(out var rumConflictExceptionValue)) onRumConflictException(
            rumConflictExceptionValue);
        else if (TryGetRumInternalServerException(
            out var rumInternalServerExceptionValue)) onRumInternalServerException(rumInternalServerExceptionValue);
        else if (TryGetRumResourceNotFoundException(
            out var rumResourceNotFoundExceptionValue)) onRumResourceNotFoundException(
            rumResourceNotFoundExceptionValue);
        else if (TryGetRumServiceQuotaExceededException(
            out var rumServiceQuotaExceededExceptionValue)) onRumServiceQuotaExceededException(
            rumServiceQuotaExceededExceptionValue);
        else if (TryGetRumValidationException(out var rumValidationExceptionValue)) onRumValidationException(
            rumValidationExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(BatchCreateRumMetricDefinitionsApiError)} holds no value.");
    }

    private static Task<BatchCreateRumMetricDefinitionsApiError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<RumValidationException>().As(AsRumValidationException),
            402 => response.Json<RumServiceQuotaExceededException>().As(AsRumServiceQuotaExceededException),
            403 => response.Json<RumAccessDeniedException>().As(AsRumAccessDeniedException),
            404 => response.Json<RumResourceNotFoundException>().As(AsRumResourceNotFoundException),
            409 => response.Json<RumConflictException>().As(AsRumConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<RumInternalServerException>().As(AsRumInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<BatchCreateRumMetricDefinitionsApiError> Response { get; } = new(Create);
}
