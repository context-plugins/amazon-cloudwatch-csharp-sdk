using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError : ApiError
{
    private readonly Optional<ApplicationSignalsResourceNotFoundException> _applicationSignalsResourceNotFoundExceptionValue;

    private readonly Optional<ApplicationSignalsServiceQuotaExceededException> _applicationSignalsServiceQuotaExceededExceptionValue;

    private readonly Optional<ApplicationSignalsThrottlingException> _applicationSignalsThrottlingExceptionValue;

    private TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError(Optional<ApplicationSignalsResourceNotFoundException> applicationSignalsResourceNotFoundExceptionValue,
        Optional<ApplicationSignalsServiceQuotaExceededException> applicationSignalsServiceQuotaExceededExceptionValue,
        Optional<ApplicationSignalsThrottlingException> applicationSignalsThrottlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _applicationSignalsResourceNotFoundExceptionValue = applicationSignalsResourceNotFoundExceptionValue;
        _applicationSignalsServiceQuotaExceededExceptionValue = applicationSignalsServiceQuotaExceededExceptionValue;
        _applicationSignalsThrottlingExceptionValue = applicationSignalsThrottlingExceptionValue;
    }

    private static TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError AsApplicationSignalsResourceNotFoundException(ApplicationSignalsResourceNotFoundException value) =>
        new(Optional<ApplicationSignalsResourceNotFoundException>.Some(value), default, default, default);

    private static TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError AsApplicationSignalsServiceQuotaExceededException(ApplicationSignalsServiceQuotaExceededException value) =>
        new(default, Optional<ApplicationSignalsServiceQuotaExceededException>.Some(value), default, default);

    private static TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError AsApplicationSignalsThrottlingException(ApplicationSignalsThrottlingException value) =>
        new(default, default, Optional<ApplicationSignalsThrottlingException>.Some(value), default);

    private static TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value) =>
        _applicationSignalsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetApplicationSignalsServiceQuotaExceededException([NotNullWhen(true)] out ApplicationSignalsServiceQuotaExceededException? value) =>
        _applicationSignalsServiceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value) =>
        _applicationSignalsThrottlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApplicationSignalsResourceNotFoundException, TResult> onApplicationSignalsResourceNotFoundException,
        Func<ApplicationSignalsServiceQuotaExceededException, TResult> onApplicationSignalsServiceQuotaExceededException,
        Func<ApplicationSignalsThrottlingException, TResult> onApplicationSignalsThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApplicationSignalsResourceNotFoundException(
                out var applicationSignalsResourceNotFoundExceptionValue) => onApplicationSignalsResourceNotFoundException(
                applicationSignalsResourceNotFoundExceptionValue),
            _ when TryGetApplicationSignalsServiceQuotaExceededException(
                out var applicationSignalsServiceQuotaExceededExceptionValue) => onApplicationSignalsServiceQuotaExceededException(
                applicationSignalsServiceQuotaExceededExceptionValue),
            _ when TryGetApplicationSignalsThrottlingException(
                out var applicationSignalsThrottlingExceptionValue) => onApplicationSignalsThrottlingException(
                applicationSignalsThrottlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError)} holds no value.")
        };

    public void Match(Action<ApplicationSignalsResourceNotFoundException> onApplicationSignalsResourceNotFoundException,
        Action<ApplicationSignalsServiceQuotaExceededException> onApplicationSignalsServiceQuotaExceededException,
        Action<ApplicationSignalsThrottlingException> onApplicationSignalsThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetApplicationSignalsResourceNotFoundException(
            out var applicationSignalsResourceNotFoundExceptionValue)) onApplicationSignalsResourceNotFoundException(
            applicationSignalsResourceNotFoundExceptionValue);
        else if (TryGetApplicationSignalsServiceQuotaExceededException(
            out var applicationSignalsServiceQuotaExceededExceptionValue)) onApplicationSignalsServiceQuotaExceededException(
            applicationSignalsServiceQuotaExceededExceptionValue);
        else if (TryGetApplicationSignalsThrottlingException(
            out var applicationSignalsThrottlingExceptionValue)) onApplicationSignalsThrottlingException(
            applicationSignalsThrottlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError)} holds no value.");
    }

    private static Task<TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            402 => response.Json<ApplicationSignalsServiceQuotaExceededException>().As(
                AsApplicationSignalsServiceQuotaExceededException),
            404 => response.Json<ApplicationSignalsResourceNotFoundException>().As(
                AsApplicationSignalsResourceNotFoundException),
            429 => response.Json<ApplicationSignalsThrottlingException>().As(AsApplicationSignalsThrottlingException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<TagResourceAmazonCloudWatchAmazonCloudwatchApiApiVariantLlulzsError> Response { get; } = new(
        Create);
}
