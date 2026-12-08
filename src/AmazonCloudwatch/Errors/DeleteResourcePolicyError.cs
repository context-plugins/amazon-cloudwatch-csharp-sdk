using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class DeleteResourcePolicyError : ApiError
{
    private readonly Optional<InvalidPolicyRevisionIdException> _invalidPolicyRevisionIdExceptionValue;

    private readonly Optional<PolicyNotFoundException> _policyNotFoundExceptionValue;

    private readonly Optional<RumAccessDeniedException> _rumAccessDeniedExceptionValue;

    private readonly Optional<RumConflictException> _rumConflictExceptionValue;

    private readonly Optional<RumInternalServerException> _rumInternalServerExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private DeleteResourcePolicyError(Optional<InvalidPolicyRevisionIdException> invalidPolicyRevisionIdExceptionValue,
        Optional<PolicyNotFoundException> policyNotFoundExceptionValue,
        Optional<RumAccessDeniedException> rumAccessDeniedExceptionValue,
        Optional<RumConflictException> rumConflictExceptionValue,
        Optional<RumInternalServerException> rumInternalServerExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _invalidPolicyRevisionIdExceptionValue = invalidPolicyRevisionIdExceptionValue;
        _policyNotFoundExceptionValue = policyNotFoundExceptionValue;
        _rumAccessDeniedExceptionValue = rumAccessDeniedExceptionValue;
        _rumConflictExceptionValue = rumConflictExceptionValue;
        _rumInternalServerExceptionValue = rumInternalServerExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static DeleteResourcePolicyError AsInvalidPolicyRevisionIdException(InvalidPolicyRevisionIdException value) =>
        new(
            Optional<InvalidPolicyRevisionIdException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static DeleteResourcePolicyError AsPolicyNotFoundException(PolicyNotFoundException value) =>
        new(default, Optional<PolicyNotFoundException>.Some(value), default, default, default, default, default);

    private static DeleteResourcePolicyError AsRumAccessDeniedException(RumAccessDeniedException value) =>
        new(default, default, Optional<RumAccessDeniedException>.Some(value), default, default, default, default);

    private static DeleteResourcePolicyError AsRumConflictException(RumConflictException value) =>
        new(default, default, default, Optional<RumConflictException>.Some(value), default, default, default);

    private static DeleteResourcePolicyError AsRumInternalServerException(RumInternalServerException value) =>
        new(default, default, default, default, Optional<RumInternalServerException>.Some(value), default, default);

    private static DeleteResourcePolicyError AsThrottlingException(ThrottlingException value) =>
        new(default, default, default, default, default, Optional<ThrottlingException>.Some(value), default);

    private static DeleteResourcePolicyError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetInvalidPolicyRevisionIdException([NotNullWhen(true)] out InvalidPolicyRevisionIdException? value) =>
        _invalidPolicyRevisionIdExceptionValue.TryGetValue(out value);

    public bool TryGetPolicyNotFoundException([NotNullWhen(true)] out PolicyNotFoundException? value) =>
        _policyNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetRumAccessDeniedException([NotNullWhen(true)] out RumAccessDeniedException? value) =>
        _rumAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetRumConflictException([NotNullWhen(true)] out RumConflictException? value) =>
        _rumConflictExceptionValue.TryGetValue(out value);

    public bool TryGetRumInternalServerException([NotNullWhen(true)] out RumInternalServerException? value) =>
        _rumInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<InvalidPolicyRevisionIdException, TResult> onInvalidPolicyRevisionIdException,
        Func<PolicyNotFoundException, TResult> onPolicyNotFoundException,
        Func<RumAccessDeniedException, TResult> onRumAccessDeniedException,
        Func<RumConflictException, TResult> onRumConflictException,
        Func<RumInternalServerException, TResult> onRumInternalServerException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetInvalidPolicyRevisionIdException(
                out var invalidPolicyRevisionIdExceptionValue) => onInvalidPolicyRevisionIdException(
                invalidPolicyRevisionIdExceptionValue),
            _ when TryGetPolicyNotFoundException(out var policyNotFoundExceptionValue) => onPolicyNotFoundException(
                policyNotFoundExceptionValue),
            _ when TryGetRumAccessDeniedException(out var rumAccessDeniedExceptionValue) => onRumAccessDeniedException(
                rumAccessDeniedExceptionValue),
            _ when TryGetRumConflictException(out var rumConflictExceptionValue) => onRumConflictException(
                rumConflictExceptionValue),
            _ when TryGetRumInternalServerException(
                out var rumInternalServerExceptionValue) => onRumInternalServerException(
                rumInternalServerExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteResourcePolicyError)} holds no value.")
        };

    public void Match(Action<InvalidPolicyRevisionIdException> onInvalidPolicyRevisionIdException,
        Action<PolicyNotFoundException> onPolicyNotFoundException,
        Action<RumAccessDeniedException> onRumAccessDeniedException,
        Action<RumConflictException> onRumConflictException,
        Action<RumInternalServerException> onRumInternalServerException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetInvalidPolicyRevisionIdException(
            out var invalidPolicyRevisionIdExceptionValue)) onInvalidPolicyRevisionIdException(
            invalidPolicyRevisionIdExceptionValue);
        else if (TryGetPolicyNotFoundException(out var policyNotFoundExceptionValue)) onPolicyNotFoundException(
            policyNotFoundExceptionValue);
        else if (TryGetRumAccessDeniedException(out var rumAccessDeniedExceptionValue)) onRumAccessDeniedException(
            rumAccessDeniedExceptionValue);
        else if (TryGetRumConflictException(out var rumConflictExceptionValue)) onRumConflictException(
            rumConflictExceptionValue);
        else if (TryGetRumInternalServerException(
            out var rumInternalServerExceptionValue)) onRumInternalServerException(rumInternalServerExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteResourcePolicyError)} holds no value.");
    }

    private static Task<DeleteResourcePolicyError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<InvalidPolicyRevisionIdException>().As(AsInvalidPolicyRevisionIdException),
            403 => response.Json<RumAccessDeniedException>().As(AsRumAccessDeniedException),
            404 => response.Json<PolicyNotFoundException>().As(AsPolicyNotFoundException),
            409 => response.Json<RumConflictException>().As(AsRumConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<RumInternalServerException>().As(AsRumInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteResourcePolicyError> Response { get; } = new(Create);
}
