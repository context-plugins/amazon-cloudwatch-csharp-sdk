using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError : ApiError
{
    private readonly Optional<ApplicationSignalsResourceNotFoundException> _applicationSignalsResourceNotFoundExceptionValue;

    private readonly Optional<ApplicationSignalsThrottlingException> _applicationSignalsThrottlingExceptionValue;

    private UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError(Optional<ApplicationSignalsResourceNotFoundException> applicationSignalsResourceNotFoundExceptionValue,
        Optional<ApplicationSignalsThrottlingException> applicationSignalsThrottlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _applicationSignalsResourceNotFoundExceptionValue = applicationSignalsResourceNotFoundExceptionValue;
        _applicationSignalsThrottlingExceptionValue = applicationSignalsThrottlingExceptionValue;
    }

    private static UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError AsApplicationSignalsResourceNotFoundException(ApplicationSignalsResourceNotFoundException value) =>
        new(Optional<ApplicationSignalsResourceNotFoundException>.Some(value), default, default);

    private static UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError AsApplicationSignalsThrottlingException(ApplicationSignalsThrottlingException value) =>
        new(default, Optional<ApplicationSignalsThrottlingException>.Some(value), default);

    private static UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value) =>
        _applicationSignalsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value) =>
        _applicationSignalsThrottlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApplicationSignalsResourceNotFoundException, TResult> onApplicationSignalsResourceNotFoundException,
        Func<ApplicationSignalsThrottlingException, TResult> onApplicationSignalsThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApplicationSignalsResourceNotFoundException(
                out var applicationSignalsResourceNotFoundExceptionValue) => onApplicationSignalsResourceNotFoundException(
                applicationSignalsResourceNotFoundExceptionValue),
            _ when TryGetApplicationSignalsThrottlingException(
                out var applicationSignalsThrottlingExceptionValue) => onApplicationSignalsThrottlingException(
                applicationSignalsThrottlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError)} holds no value.")
        };

    public void Match(Action<ApplicationSignalsResourceNotFoundException> onApplicationSignalsResourceNotFoundException,
        Action<ApplicationSignalsThrottlingException> onApplicationSignalsThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetApplicationSignalsResourceNotFoundException(
            out var applicationSignalsResourceNotFoundExceptionValue)) onApplicationSignalsResourceNotFoundException(
            applicationSignalsResourceNotFoundExceptionValue);
        else if (TryGetApplicationSignalsThrottlingException(
            out var applicationSignalsThrottlingExceptionValue)) onApplicationSignalsThrottlingException(
            applicationSignalsThrottlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError)} holds no value.");
    }

    private static Task<UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 => response.Json<ApplicationSignalsResourceNotFoundException>().As(
                AsApplicationSignalsResourceNotFoundException),
            429 => response.Json<ApplicationSignalsThrottlingException>().As(AsApplicationSignalsThrottlingException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UntagResourceAmazonCloudWatchAmazonCloudwatchApiApiPostError> Response { get; } = new(
        Create);
}
