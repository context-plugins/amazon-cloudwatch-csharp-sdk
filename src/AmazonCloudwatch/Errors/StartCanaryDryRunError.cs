using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class StartCanaryDryRunError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<SyntheticsAccessDeniedException> _syntheticsAccessDeniedExceptionValue;

    private readonly Optional<SyntheticsInternalServerException> _syntheticsInternalServerExceptionValue;

    private readonly Optional<SyntheticsResourceNotFoundException> _syntheticsResourceNotFoundExceptionValue;

    private readonly Optional<SyntheticsValidationException> _syntheticsValidationExceptionValue;

    private StartCanaryDryRunError(Optional<ConflictException> conflictExceptionValue,
        Optional<SyntheticsAccessDeniedException> syntheticsAccessDeniedExceptionValue,
        Optional<SyntheticsInternalServerException> syntheticsInternalServerExceptionValue,
        Optional<SyntheticsResourceNotFoundException> syntheticsResourceNotFoundExceptionValue,
        Optional<SyntheticsValidationException> syntheticsValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _syntheticsAccessDeniedExceptionValue = syntheticsAccessDeniedExceptionValue;
        _syntheticsInternalServerExceptionValue = syntheticsInternalServerExceptionValue;
        _syntheticsResourceNotFoundExceptionValue = syntheticsResourceNotFoundExceptionValue;
        _syntheticsValidationExceptionValue = syntheticsValidationExceptionValue;
    }

    private static StartCanaryDryRunError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default, default);

    private static StartCanaryDryRunError AsSyntheticsAccessDeniedException(SyntheticsAccessDeniedException value) =>
        new(default, Optional<SyntheticsAccessDeniedException>.Some(value), default, default, default, default);

    private static StartCanaryDryRunError AsSyntheticsInternalServerException(SyntheticsInternalServerException value) =>
        new(default, default, Optional<SyntheticsInternalServerException>.Some(value), default, default, default);

    private static StartCanaryDryRunError AsSyntheticsResourceNotFoundException(SyntheticsResourceNotFoundException value) =>
        new(default, default, default, Optional<SyntheticsResourceNotFoundException>.Some(value), default, default);

    private static StartCanaryDryRunError AsSyntheticsValidationException(SyntheticsValidationException value) =>
        new(default, default, default, default, Optional<SyntheticsValidationException>.Some(value), default);

    private static StartCanaryDryRunError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsAccessDeniedException([NotNullWhen(true)] out SyntheticsAccessDeniedException? value) =>
        _syntheticsAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value) =>
        _syntheticsInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value) =>
        _syntheticsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value) =>
        _syntheticsValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<SyntheticsAccessDeniedException, TResult> onSyntheticsAccessDeniedException,
        Func<SyntheticsInternalServerException, TResult> onSyntheticsInternalServerException,
        Func<SyntheticsResourceNotFoundException, TResult> onSyntheticsResourceNotFoundException,
        Func<SyntheticsValidationException, TResult> onSyntheticsValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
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
            _ => throw new InvalidOperationException($"{nameof(StartCanaryDryRunError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<SyntheticsAccessDeniedException> onSyntheticsAccessDeniedException,
        Action<SyntheticsInternalServerException> onSyntheticsInternalServerException,
        Action<SyntheticsResourceNotFoundException> onSyntheticsResourceNotFoundException,
        Action<SyntheticsValidationException> onSyntheticsValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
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
        else throw new InvalidOperationException($"{nameof(StartCanaryDryRunError)} holds no value.");
    }

    private static Task<StartCanaryDryRunError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SyntheticsValidationException>().As(AsSyntheticsValidationException),
            403 => response.Json<SyntheticsAccessDeniedException>().As(AsSyntheticsAccessDeniedException),
            404 => response.Json<SyntheticsResourceNotFoundException>().As(AsSyntheticsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            500 => response.Json<SyntheticsInternalServerException>().As(AsSyntheticsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<StartCanaryDryRunError> Response { get; } = new(Create);
}
