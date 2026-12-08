using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class GetAppMonitorDataError : ApiError
{
    private readonly Optional<RumAccessDeniedException> _rumAccessDeniedExceptionValue;

    private readonly Optional<RumInternalServerException> _rumInternalServerExceptionValue;

    private readonly Optional<RumResourceNotFoundException> _rumResourceNotFoundExceptionValue;

    private readonly Optional<RumValidationException> _rumValidationExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private GetAppMonitorDataError(Optional<RumAccessDeniedException> rumAccessDeniedExceptionValue,
        Optional<RumInternalServerException> rumInternalServerExceptionValue,
        Optional<RumResourceNotFoundException> rumResourceNotFoundExceptionValue,
        Optional<RumValidationException> rumValidationExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _rumAccessDeniedExceptionValue = rumAccessDeniedExceptionValue;
        _rumInternalServerExceptionValue = rumInternalServerExceptionValue;
        _rumResourceNotFoundExceptionValue = rumResourceNotFoundExceptionValue;
        _rumValidationExceptionValue = rumValidationExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static GetAppMonitorDataError AsRumAccessDeniedException(RumAccessDeniedException value) =>
        new(Optional<RumAccessDeniedException>.Some(value), default, default, default, default, default);

    private static GetAppMonitorDataError AsRumInternalServerException(RumInternalServerException value) =>
        new(default, Optional<RumInternalServerException>.Some(value), default, default, default, default);

    private static GetAppMonitorDataError AsRumResourceNotFoundException(RumResourceNotFoundException value) =>
        new(default, default, Optional<RumResourceNotFoundException>.Some(value), default, default, default);

    private static GetAppMonitorDataError AsRumValidationException(RumValidationException value) =>
        new(default, default, default, Optional<RumValidationException>.Some(value), default, default);

    private static GetAppMonitorDataError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static GetAppMonitorDataError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value) =>
        _rumAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value) =>
        _rumInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetRumResourceNotFoundException([NotNullWhen(true)] out RumResourceNotFoundException? value) =>
        _rumResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value) =>
        _rumValidationExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RumAccessDeniedException, TResult> onRumAccessDeniedException,
        Func<RumInternalServerException, TResult> onRumInternalServerException,
        Func<RumResourceNotFoundException, TResult> onRumResourceNotFoundException,
        Func<RumValidationException, TResult> onRumValidationException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetRumAccessDeniedException(out var rumAccessDeniedExceptionValue) => onRumAccessDeniedException(
                rumAccessDeniedExceptionValue),
            _ when TryGetRumInternalServerException(
                out var rumInternalServerExceptionValue) => onRumInternalServerException(
                rumInternalServerExceptionValue),
            _ when TryGetRumResourceNotFoundException(
                out var rumResourceNotFoundExceptionValue) => onRumResourceNotFoundException(
                rumResourceNotFoundExceptionValue),
            _ when TryGetRumValidationException(out var rumValidationExceptionValue) => onRumValidationException(
                rumValidationExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetAppMonitorDataError)} holds no value.")
        };

    public void Match(Action<RumAccessDeniedException> onRumAccessDeniedException,
        Action<RumInternalServerException> onRumInternalServerException,
        Action<RumResourceNotFoundException> onRumResourceNotFoundException,
        Action<RumValidationException> onRumValidationException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetRumAccessDeniedException(out var rumAccessDeniedExceptionValue)) onRumAccessDeniedException(
            rumAccessDeniedExceptionValue);
        else if (TryGetRumInternalServerException(
            out var rumInternalServerExceptionValue)) onRumInternalServerException(rumInternalServerExceptionValue);
        else if (TryGetRumResourceNotFoundException(
            out var rumResourceNotFoundExceptionValue)) onRumResourceNotFoundException(
            rumResourceNotFoundExceptionValue);
        else if (TryGetRumValidationException(out var rumValidationExceptionValue)) onRumValidationException(
            rumValidationExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetAppMonitorDataError)} holds no value.");
    }

    private static Task<GetAppMonitorDataError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<RumValidationException>().As(AsRumValidationException),
            403 => response.Json<RumAccessDeniedException>().As(AsRumAccessDeniedException),
            404 => response.Json<RumResourceNotFoundException>().As(AsRumResourceNotFoundException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<RumInternalServerException>().As(AsRumInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetAppMonitorDataError> Response { get; } = new(Create);
}
