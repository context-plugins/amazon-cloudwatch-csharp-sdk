using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class DescribeCanariesLastRun2Error : ApiError
{
    private readonly Optional<SyntheticsInternalServerException> _syntheticsInternalServerExceptionValue;

    private readonly Optional<SyntheticsValidationException> _syntheticsValidationExceptionValue;

    private DescribeCanariesLastRun2Error(Optional<SyntheticsInternalServerException> syntheticsInternalServerExceptionValue,
        Optional<SyntheticsValidationException> syntheticsValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _syntheticsInternalServerExceptionValue = syntheticsInternalServerExceptionValue;
        _syntheticsValidationExceptionValue = syntheticsValidationExceptionValue;
    }

    private static DescribeCanariesLastRun2Error AsSyntheticsInternalServerException(SyntheticsInternalServerException value) =>
        new(Optional<SyntheticsInternalServerException>.Some(value), default, default);

    private static DescribeCanariesLastRun2Error AsSyntheticsValidationException(SyntheticsValidationException value) =>
        new(default, Optional<SyntheticsValidationException>.Some(value), default);

    private static DescribeCanariesLastRun2Error AsFallback(RawError value) =>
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
            _ => throw new InvalidOperationException($"{nameof(DescribeCanariesLastRun2Error)} holds no value.")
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
        else throw new InvalidOperationException($"{nameof(DescribeCanariesLastRun2Error)} holds no value.");
    }

    private static Task<DescribeCanariesLastRun2Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SyntheticsValidationException>().As(AsSyntheticsValidationException),
            500 => response.Json<SyntheticsInternalServerException>().As(AsSyntheticsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DescribeCanariesLastRun2Error> Response { get; } = new(Create);
}
