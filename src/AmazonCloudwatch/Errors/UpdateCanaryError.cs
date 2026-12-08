using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class UpdateCanaryError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<RequestEntityTooLargeException> _requestEntityTooLargeExceptionValue;

    private readonly Optional<SyntheticsAccessDeniedException> _syntheticsAccessDeniedExceptionValue;

    private readonly Optional<SyntheticsInternalServerException> _syntheticsInternalServerExceptionValue;

    private readonly Optional<SyntheticsResourceNotFoundException> _syntheticsResourceNotFoundExceptionValue;

    private readonly Optional<SyntheticsValidationException> _syntheticsValidationExceptionValue;

    private UpdateCanaryError(Optional<ConflictException> conflictExceptionValue,
        Optional<RequestEntityTooLargeException> requestEntityTooLargeExceptionValue,
        Optional<SyntheticsAccessDeniedException> syntheticsAccessDeniedExceptionValue,
        Optional<SyntheticsInternalServerException> syntheticsInternalServerExceptionValue,
        Optional<SyntheticsResourceNotFoundException> syntheticsResourceNotFoundExceptionValue,
        Optional<SyntheticsValidationException> syntheticsValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _requestEntityTooLargeExceptionValue = requestEntityTooLargeExceptionValue;
        _syntheticsAccessDeniedExceptionValue = syntheticsAccessDeniedExceptionValue;
        _syntheticsInternalServerExceptionValue = syntheticsInternalServerExceptionValue;
        _syntheticsResourceNotFoundExceptionValue = syntheticsResourceNotFoundExceptionValue;
        _syntheticsValidationExceptionValue = syntheticsValidationExceptionValue;
    }

    private static UpdateCanaryError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default, default, default);

    private static UpdateCanaryError AsRequestEntityTooLargeException(RequestEntityTooLargeException value) =>
        new(default, Optional<RequestEntityTooLargeException>.Some(value), default, default, default, default, default);

    private static UpdateCanaryError AsSyntheticsAccessDeniedException(SyntheticsAccessDeniedException value) =>
        new(
            default,
            default,
            Optional<SyntheticsAccessDeniedException>.Some(value),
            default,
            default,
            default,
            default);

    private static UpdateCanaryError AsSyntheticsInternalServerException(SyntheticsInternalServerException value) =>
        new(
            default,
            default,
            default,
            Optional<SyntheticsInternalServerException>.Some(value),
            default,
            default,
            default);

    private static UpdateCanaryError AsSyntheticsResourceNotFoundException(SyntheticsResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<SyntheticsResourceNotFoundException>.Some(value),
            default,
            default);

    private static UpdateCanaryError AsSyntheticsValidationException(SyntheticsValidationException value) =>
        new(default, default, default, default, default, Optional<SyntheticsValidationException>.Some(value), default);

    private static UpdateCanaryError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetRequestEntityTooLargeException([NotNullWhen(true)] out RequestEntityTooLargeException? value) =>
        _requestEntityTooLargeExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsAccessDeniedException([NotNullWhen(true)] out SyntheticsAccessDeniedException? value) =>
        _syntheticsAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value) =>
        _syntheticsInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value) =>
        _syntheticsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value) =>
        _syntheticsValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<RequestEntityTooLargeException, TResult> onRequestEntityTooLargeException,
        Func<SyntheticsAccessDeniedException, TResult> onSyntheticsAccessDeniedException,
        Func<SyntheticsInternalServerException, TResult> onSyntheticsInternalServerException,
        Func<SyntheticsResourceNotFoundException, TResult> onSyntheticsResourceNotFoundException,
        Func<SyntheticsValidationException, TResult> onSyntheticsValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetRequestEntityTooLargeException(
                out var requestEntityTooLargeExceptionValue) => onRequestEntityTooLargeException(
                requestEntityTooLargeExceptionValue),
            _ when TryGetSyntheticsAccessDeniedException(
                out var syntheticsAccessDeniedExceptionValue) => onSyntheticsAccessDeniedException(
                syntheticsAccessDeniedExceptionValue),
            _ when TryGetSyntheticsInternalServerException(
                out var syntheticsInternalServerExceptionValue) => onSyntheticsInternalServerException(
                syntheticsInternalServerExceptionValue),
            _ when TryGetSyntheticsResourceNotFoundException(
                out var syntheticsResourceNotFoundExceptionValue) => onSyntheticsResourceNotFoundException(
                syntheticsResourceNotFoundExceptionValue),
            _ when TryGetSyntheticsValidationException(
                out var syntheticsValidationExceptionValue) => onSyntheticsValidationException(
                syntheticsValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateCanaryError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<RequestEntityTooLargeException> onRequestEntityTooLargeException,
        Action<SyntheticsAccessDeniedException> onSyntheticsAccessDeniedException,
        Action<SyntheticsInternalServerException> onSyntheticsInternalServerException,
        Action<SyntheticsResourceNotFoundException> onSyntheticsResourceNotFoundException,
        Action<SyntheticsValidationException> onSyntheticsValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetRequestEntityTooLargeException(
            out var requestEntityTooLargeExceptionValue)) onRequestEntityTooLargeException(
            requestEntityTooLargeExceptionValue);
        else if (TryGetSyntheticsAccessDeniedException(
            out var syntheticsAccessDeniedExceptionValue)) onSyntheticsAccessDeniedException(
            syntheticsAccessDeniedExceptionValue);
        else if (TryGetSyntheticsInternalServerException(
            out var syntheticsInternalServerExceptionValue)) onSyntheticsInternalServerException(
            syntheticsInternalServerExceptionValue);
        else if (TryGetSyntheticsResourceNotFoundException(
            out var syntheticsResourceNotFoundExceptionValue)) onSyntheticsResourceNotFoundException(
            syntheticsResourceNotFoundExceptionValue);
        else if (TryGetSyntheticsValidationException(
            out var syntheticsValidationExceptionValue)) onSyntheticsValidationException(
            syntheticsValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateCanaryError)} holds no value.");
    }

    private static Task<UpdateCanaryError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SyntheticsValidationException>().As(AsSyntheticsValidationException),
            403 => response.Json<SyntheticsAccessDeniedException>().As(AsSyntheticsAccessDeniedException),
            404 => response.Json<SyntheticsResourceNotFoundException>().As(AsSyntheticsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            413 => response.Json<RequestEntityTooLargeException>().As(AsRequestEntityTooLargeException),
            500 => response.Json<SyntheticsInternalServerException>().As(AsSyntheticsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateCanaryError> Response { get; } = new(Create);
}
