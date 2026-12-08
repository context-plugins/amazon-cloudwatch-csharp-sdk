using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class ListServiceLevelObjectiveExclusionWindowsError : ApiError
{
    private readonly Optional<ApplicationSignalsResourceNotFoundException> _applicationSignalsResourceNotFoundExceptionValue;

    private readonly Optional<ApplicationSignalsThrottlingException> _applicationSignalsThrottlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private ListServiceLevelObjectiveExclusionWindowsError(Optional<ApplicationSignalsResourceNotFoundException> applicationSignalsResourceNotFoundExceptionValue,
        Optional<ApplicationSignalsThrottlingException> applicationSignalsThrottlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _applicationSignalsResourceNotFoundExceptionValue = applicationSignalsResourceNotFoundExceptionValue;
        _applicationSignalsThrottlingExceptionValue = applicationSignalsThrottlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static ListServiceLevelObjectiveExclusionWindowsError AsApplicationSignalsResourceNotFoundException(ApplicationSignalsResourceNotFoundException value) =>
        new(Optional<ApplicationSignalsResourceNotFoundException>.Some(value), default, default, default);

    private static ListServiceLevelObjectiveExclusionWindowsError AsApplicationSignalsThrottlingException(ApplicationSignalsThrottlingException value) =>
        new(default, Optional<ApplicationSignalsThrottlingException>.Some(value), default, default);

    private static ListServiceLevelObjectiveExclusionWindowsError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static ListServiceLevelObjectiveExclusionWindowsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApplicationSignalsResourceNotFoundException([NotNullWhen(true)] out ApplicationSignalsResourceNotFoundException? value) =>
        _applicationSignalsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value) =>
        _applicationSignalsThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApplicationSignalsResourceNotFoundException, TResult> onApplicationSignalsResourceNotFoundException,
        Func<ApplicationSignalsThrottlingException, TResult> onApplicationSignalsThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApplicationSignalsResourceNotFoundException(
                out var applicationSignalsResourceNotFoundExceptionValue) => onApplicationSignalsResourceNotFoundException(
                applicationSignalsResourceNotFoundExceptionValue),
            _ when TryGetApplicationSignalsThrottlingException(
                out var applicationSignalsThrottlingExceptionValue) => onApplicationSignalsThrottlingException(
                applicationSignalsThrottlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException(
                $"{nameof(ListServiceLevelObjectiveExclusionWindowsError)} holds no value.")
        };

    public void Match(Action<ApplicationSignalsResourceNotFoundException> onApplicationSignalsResourceNotFoundException,
        Action<ApplicationSignalsThrottlingException> onApplicationSignalsThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetApplicationSignalsResourceNotFoundException(
            out var applicationSignalsResourceNotFoundExceptionValue)) onApplicationSignalsResourceNotFoundException(
            applicationSignalsResourceNotFoundExceptionValue);
        else if (TryGetApplicationSignalsThrottlingException(
            out var applicationSignalsThrottlingExceptionValue)) onApplicationSignalsThrottlingException(
            applicationSignalsThrottlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException(
            $"{nameof(ListServiceLevelObjectiveExclusionWindowsError)} holds no value.");
    }

    private static Task<ListServiceLevelObjectiveExclusionWindowsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            404 => response.Json<ApplicationSignalsResourceNotFoundException>().As(
                AsApplicationSignalsResourceNotFoundException),
            429 => response.Json<ApplicationSignalsThrottlingException>().As(AsApplicationSignalsThrottlingException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListServiceLevelObjectiveExclusionWindowsError> Response { get; } = new(Create);
}
