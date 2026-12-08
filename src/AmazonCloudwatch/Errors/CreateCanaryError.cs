using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class CreateCanaryError : ApiError
{
    private readonly Optional<RequestEntityTooLargeException> _requestEntityTooLargeExceptionValue;

    private readonly Optional<SyntheticsInternalServerException> _syntheticsInternalServerExceptionValue;

    private readonly Optional<SyntheticsValidationException> _syntheticsValidationExceptionValue;

    private CreateCanaryError(Optional<RequestEntityTooLargeException> requestEntityTooLargeExceptionValue,
        Optional<SyntheticsInternalServerException> syntheticsInternalServerExceptionValue,
        Optional<SyntheticsValidationException> syntheticsValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _requestEntityTooLargeExceptionValue = requestEntityTooLargeExceptionValue;
        _syntheticsInternalServerExceptionValue = syntheticsInternalServerExceptionValue;
        _syntheticsValidationExceptionValue = syntheticsValidationExceptionValue;
    }

    private static CreateCanaryError AsRequestEntityTooLargeException(RequestEntityTooLargeException value) =>
        new(Optional<RequestEntityTooLargeException>.Some(value), default, default, default);

    private static CreateCanaryError AsSyntheticsInternalServerException(SyntheticsInternalServerException value) =>
        new(default, Optional<SyntheticsInternalServerException>.Some(value), default, default);

    private static CreateCanaryError AsSyntheticsValidationException(SyntheticsValidationException value) =>
        new(default, default, Optional<SyntheticsValidationException>.Some(value), default);

    private static CreateCanaryError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetRequestEntityTooLargeException([NotNullWhen(true)] out RequestEntityTooLargeException? value) =>
        _requestEntityTooLargeExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value) =>
        _syntheticsInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value) =>
        _syntheticsValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RequestEntityTooLargeException, TResult> onRequestEntityTooLargeException,
        Func<SyntheticsInternalServerException, TResult> onSyntheticsInternalServerException,
        Func<SyntheticsValidationException, TResult> onSyntheticsValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetRequestEntityTooLargeException(
                out var requestEntityTooLargeExceptionValue) => onRequestEntityTooLargeException(
                requestEntityTooLargeExceptionValue),
            _ when TryGetSyntheticsInternalServerException(
                out var syntheticsInternalServerExceptionValue) => onSyntheticsInternalServerException(
                syntheticsInternalServerExceptionValue),
            _ when TryGetSyntheticsValidationException(
                out var syntheticsValidationExceptionValue) => onSyntheticsValidationException(
                syntheticsValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateCanaryError)} holds no value.")
        };

    public void Match(Action<RequestEntityTooLargeException> onRequestEntityTooLargeException,
        Action<SyntheticsInternalServerException> onSyntheticsInternalServerException,
        Action<SyntheticsValidationException> onSyntheticsValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetRequestEntityTooLargeException(
            out var requestEntityTooLargeExceptionValue)) onRequestEntityTooLargeException(
            requestEntityTooLargeExceptionValue);
        else if (TryGetSyntheticsInternalServerException(
            out var syntheticsInternalServerExceptionValue)) onSyntheticsInternalServerException(
            syntheticsInternalServerExceptionValue);
        else if (TryGetSyntheticsValidationException(
            out var syntheticsValidationExceptionValue)) onSyntheticsValidationException(
            syntheticsValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateCanaryError)} holds no value.");
    }

    private static Task<CreateCanaryError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SyntheticsValidationException>().As(AsSyntheticsValidationException),
            413 => response.Json<RequestEntityTooLargeException>().As(AsRequestEntityTooLargeException),
            500 => response.Json<SyntheticsInternalServerException>().As(AsSyntheticsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateCanaryError> Response { get; } = new(Create);
}
