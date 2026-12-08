using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class AssociateResourceError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<SyntheticsInternalServerException> _syntheticsInternalServerExceptionValue;

    private readonly Optional<SyntheticsResourceNotFoundException> _syntheticsResourceNotFoundExceptionValue;

    private readonly Optional<SyntheticsServiceQuotaExceededException> _syntheticsServiceQuotaExceededExceptionValue;

    private readonly Optional<SyntheticsValidationException> _syntheticsValidationExceptionValue;

    private AssociateResourceError(Optional<ConflictException> conflictExceptionValue,
        Optional<SyntheticsInternalServerException> syntheticsInternalServerExceptionValue,
        Optional<SyntheticsResourceNotFoundException> syntheticsResourceNotFoundExceptionValue,
        Optional<SyntheticsServiceQuotaExceededException> syntheticsServiceQuotaExceededExceptionValue,
        Optional<SyntheticsValidationException> syntheticsValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _syntheticsInternalServerExceptionValue = syntheticsInternalServerExceptionValue;
        _syntheticsResourceNotFoundExceptionValue = syntheticsResourceNotFoundExceptionValue;
        _syntheticsServiceQuotaExceededExceptionValue = syntheticsServiceQuotaExceededExceptionValue;
        _syntheticsValidationExceptionValue = syntheticsValidationExceptionValue;
    }

    private static AssociateResourceError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default, default);

    private static AssociateResourceError AsSyntheticsInternalServerException(SyntheticsInternalServerException value) =>
        new(default, Optional<SyntheticsInternalServerException>.Some(value), default, default, default, default);

    private static AssociateResourceError AsSyntheticsResourceNotFoundException(SyntheticsResourceNotFoundException value) =>
        new(default, default, Optional<SyntheticsResourceNotFoundException>.Some(value), default, default, default);

    private static AssociateResourceError AsSyntheticsServiceQuotaExceededException(SyntheticsServiceQuotaExceededException value) =>
        new(default, default, default, Optional<SyntheticsServiceQuotaExceededException>.Some(value), default, default);

    private static AssociateResourceError AsSyntheticsValidationException(SyntheticsValidationException value) =>
        new(default, default, default, default, Optional<SyntheticsValidationException>.Some(value), default);

    private static AssociateResourceError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value) =>
        _syntheticsInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value) =>
        _syntheticsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsServiceQuotaExceededException([NotNullWhen(true)] out SyntheticsServiceQuotaExceededException? value) =>
        _syntheticsServiceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value) =>
        _syntheticsValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<SyntheticsInternalServerException, TResult> onSyntheticsInternalServerException,
        Func<SyntheticsResourceNotFoundException, TResult> onSyntheticsResourceNotFoundException,
        Func<SyntheticsServiceQuotaExceededException, TResult> onSyntheticsServiceQuotaExceededException,
        Func<SyntheticsValidationException, TResult> onSyntheticsValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetSyntheticsInternalServerException(
                out var syntheticsInternalServerExceptionValue) => onSyntheticsInternalServerException(
                syntheticsInternalServerExceptionValue),
            _ when TryGetSyntheticsResourceNotFoundException(
                out var syntheticsResourceNotFoundExceptionValue) => onSyntheticsResourceNotFoundException(
                syntheticsResourceNotFoundExceptionValue),
            _ when TryGetSyntheticsServiceQuotaExceededException(
                out var syntheticsServiceQuotaExceededExceptionValue) => onSyntheticsServiceQuotaExceededException(
                syntheticsServiceQuotaExceededExceptionValue),
            _ when TryGetSyntheticsValidationException(
                out var syntheticsValidationExceptionValue) => onSyntheticsValidationException(
                syntheticsValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(AssociateResourceError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<SyntheticsInternalServerException> onSyntheticsInternalServerException,
        Action<SyntheticsResourceNotFoundException> onSyntheticsResourceNotFoundException,
        Action<SyntheticsServiceQuotaExceededException> onSyntheticsServiceQuotaExceededException,
        Action<SyntheticsValidationException> onSyntheticsValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetSyntheticsInternalServerException(
            out var syntheticsInternalServerExceptionValue)) onSyntheticsInternalServerException(
            syntheticsInternalServerExceptionValue);
        else if (TryGetSyntheticsResourceNotFoundException(
            out var syntheticsResourceNotFoundExceptionValue)) onSyntheticsResourceNotFoundException(
            syntheticsResourceNotFoundExceptionValue);
        else if (TryGetSyntheticsServiceQuotaExceededException(
            out var syntheticsServiceQuotaExceededExceptionValue)) onSyntheticsServiceQuotaExceededException(
            syntheticsServiceQuotaExceededExceptionValue);
        else if (TryGetSyntheticsValidationException(
            out var syntheticsValidationExceptionValue)) onSyntheticsValidationException(
            syntheticsValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(AssociateResourceError)} holds no value.");
    }

    private static Task<AssociateResourceError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SyntheticsValidationException>().As(AsSyntheticsValidationException),
            402 => response.Json<SyntheticsServiceQuotaExceededException>().As(
                AsSyntheticsServiceQuotaExceededException),
            404 => response.Json<SyntheticsResourceNotFoundException>().As(AsSyntheticsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            500 => response.Json<SyntheticsInternalServerException>().As(AsSyntheticsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<AssociateResourceError> Response { get; } = new(Create);
}
