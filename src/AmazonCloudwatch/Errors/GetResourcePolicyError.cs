using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class GetResourcePolicyError : ApiError
{
    private readonly Optional<PolicyNotFoundException> _policyNotFoundExceptionValue;

    private readonly Optional<RumAccessDeniedException> _rumAccessDeniedExceptionValue;

    private readonly Optional<RumConflictException> _rumConflictExceptionValue;

    private readonly Optional<RumInternalServerException> _rumInternalServerExceptionValue;

    private readonly Optional<RumValidationException> _rumValidationExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private GetResourcePolicyError(Optional<PolicyNotFoundException> policyNotFoundExceptionValue,
        Optional<RumAccessDeniedException> rumAccessDeniedExceptionValue,
        Optional<RumConflictException> rumConflictExceptionValue,
        Optional<RumInternalServerException> rumInternalServerExceptionValue,
        Optional<RumValidationException> rumValidationExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _policyNotFoundExceptionValue = policyNotFoundExceptionValue;
        _rumAccessDeniedExceptionValue = rumAccessDeniedExceptionValue;
        _rumConflictExceptionValue = rumConflictExceptionValue;
        _rumInternalServerExceptionValue = rumInternalServerExceptionValue;
        _rumValidationExceptionValue = rumValidationExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static GetResourcePolicyError AsPolicyNotFoundException(PolicyNotFoundException value) =>
        new(Optional<PolicyNotFoundException>.Some(value), default, default, default, default, default, default);

    private static GetResourcePolicyError AsRumAccessDeniedException(RumAccessDeniedException value) =>
        new(default, Optional<RumAccessDeniedException>.Some(value), default, default, default, default, default);

    private static GetResourcePolicyError AsRumConflictException(RumConflictException value) =>
        new(default, default, Optional<RumConflictException>.Some(value), default, default, default, default);

    private static GetResourcePolicyError AsRumInternalServerException(RumInternalServerException value) =>
        new(default, default, default, Optional<RumInternalServerException>.Some(value), default, default, default);

    private static GetResourcePolicyError AsRumValidationException(RumValidationException value) =>
        new(default, default, default, default, Optional<RumValidationException>.Some(value), default, default);

    private static GetResourcePolicyError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static GetResourcePolicyError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetPolicyNotFoundException([NotNullWhen(true)] out PolicyNotFoundException? value) =>
        _policyNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value) =>
        _rumAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value) =>
        _rumConflictExceptionValue.TryGetValue(out value);

    public bool TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value) =>
        _rumInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetRumValidationException([NotNullWhen(true)] out RumValidationException? value) =>
        _rumValidationExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<PolicyNotFoundException, TResult> onPolicyNotFoundException,
        Func<RumAccessDeniedException, TResult> onRumAccessDeniedException,
        Func<RumConflictException, TResult> onRumConflictException,
        Func<RumInternalServerException, TResult> onRumInternalServerException,
        Func<RumValidationException, TResult> onRumValidationException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPolicyNotFoundException(out var policyNotFoundExceptionValue) => onPolicyNotFoundException(
                policyNotFoundExceptionValue),
            _ when TryGetRumAccessDeniedException(out var rumAccessDeniedExceptionValue) => onRumAccessDeniedException(
                rumAccessDeniedExceptionValue),
            _ when TryGetRumConflictException(out var rumConflictExceptionValue) => onRumConflictException(
                rumConflictExceptionValue),
            _ when TryGetRumInternalServerException(
                out var rumInternalServerExceptionValue) => onRumInternalServerException(
                rumInternalServerExceptionValue),
            _ when TryGetRumValidationException(out var rumValidationExceptionValue) => onRumValidationException(
                rumValidationExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetResourcePolicyError)} holds no value.")
        };

    public void Match(Action<PolicyNotFoundException> onPolicyNotFoundException,
        Action<RumAccessDeniedException> onRumAccessDeniedException,
        Action<RumConflictException> onRumConflictException,
        Action<RumInternalServerException> onRumInternalServerException,
        Action<RumValidationException> onRumValidationException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetPolicyNotFoundException(out var policyNotFoundExceptionValue)) onPolicyNotFoundException(
            policyNotFoundExceptionValue);
        else if (TryGetRumAccessDeniedException(out var rumAccessDeniedExceptionValue)) onRumAccessDeniedException(
            rumAccessDeniedExceptionValue);
        else if (TryGetRumConflictException(out var rumConflictExceptionValue)) onRumConflictException(
            rumConflictExceptionValue);
        else if (TryGetRumInternalServerException(
            out var rumInternalServerExceptionValue)) onRumInternalServerException(rumInternalServerExceptionValue);
        else if (TryGetRumValidationException(out var rumValidationExceptionValue)) onRumValidationException(
            rumValidationExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetResourcePolicyError)} holds no value.");
    }

    private static Task<GetResourcePolicyError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<RumValidationException>().As(AsRumValidationException),
            403 => response.Json<RumAccessDeniedException>().As(AsRumAccessDeniedException),
            404 => response.Json<PolicyNotFoundException>().As(AsPolicyNotFoundException),
            409 => response.Json<RumConflictException>().As(AsRumConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<RumInternalServerException>().As(AsRumInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetResourcePolicyError> Response { get; } = new(Create);
}
