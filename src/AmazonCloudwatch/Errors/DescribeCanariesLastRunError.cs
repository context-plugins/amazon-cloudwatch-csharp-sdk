using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class DescribeCanariesLastRunError : ApiError
{
    private readonly Optional<SyntheticsInternalServerException> _syntheticsInternalServerExceptionValue;

    private readonly Optional<SyntheticsValidationException> _syntheticsValidationExceptionValue;

    private DescribeCanariesLastRunError(Optional<SyntheticsInternalServerException> syntheticsInternalServerExceptionValue,
        Optional<SyntheticsValidationException> syntheticsValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _syntheticsInternalServerExceptionValue = syntheticsInternalServerExceptionValue;
        _syntheticsValidationExceptionValue = syntheticsValidationExceptionValue;
    }

    private static DescribeCanariesLastRunError AsSyntheticsInternalServerException(SyntheticsInternalServerException value) =>
        new(Optional<SyntheticsInternalServerException>.Some(value), default, default);

    private static DescribeCanariesLastRunError AsSyntheticsValidationException(SyntheticsValidationException value) =>
        new(default, Optional<SyntheticsValidationException>.Some(value), default);

    private static DescribeCanariesLastRunError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value) =>
        _syntheticsInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value) =>
        _syntheticsValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<SyntheticsInternalServerException, TResult> onSyntheticsInternalServerException,
        Func<SyntheticsValidationException, TResult> onSyntheticsValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSyntheticsInternalServerException(
                out var syntheticsInternalServerExceptionValue) => onSyntheticsInternalServerException(
                syntheticsInternalServerExceptionValue),
            _ when TryGetSyntheticsValidationException(
                out var syntheticsValidationExceptionValue) => onSyntheticsValidationException(
                syntheticsValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DescribeCanariesLastRunError)} holds no value.")
        };

    public void Match(Action<SyntheticsInternalServerException> onSyntheticsInternalServerException,
        Action<SyntheticsValidationException> onSyntheticsValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetSyntheticsInternalServerException(
            out var syntheticsInternalServerExceptionValue)) onSyntheticsInternalServerException(
            syntheticsInternalServerExceptionValue);
        else if (TryGetSyntheticsValidationException(
            out var syntheticsValidationExceptionValue)) onSyntheticsValidationException(
            syntheticsValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DescribeCanariesLastRunError)} holds no value.");
    }

    private static Task<DescribeCanariesLastRunError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SyntheticsValidationException>().As(AsSyntheticsValidationException),
            500 => response.Json<SyntheticsInternalServerException>().As(AsSyntheticsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeCanariesLastRunError> Response { get; } = new(Create);
}
