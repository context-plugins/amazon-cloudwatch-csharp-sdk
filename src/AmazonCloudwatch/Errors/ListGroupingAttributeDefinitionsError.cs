using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class ListGroupingAttributeDefinitionsError : ApiError
{
    private readonly Optional<ApplicationSignalsAccessDeniedException> _applicationSignalsAccessDeniedExceptionValue;

    private readonly Optional<ApplicationSignalsThrottlingException> _applicationSignalsThrottlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private ListGroupingAttributeDefinitionsError(Optional<ApplicationSignalsAccessDeniedException> applicationSignalsAccessDeniedExceptionValue,
        Optional<ApplicationSignalsThrottlingException> applicationSignalsThrottlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _applicationSignalsAccessDeniedExceptionValue = applicationSignalsAccessDeniedExceptionValue;
        _applicationSignalsThrottlingExceptionValue = applicationSignalsThrottlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static ListGroupingAttributeDefinitionsError AsApplicationSignalsAccessDeniedException(ApplicationSignalsAccessDeniedException value) =>
        new(Optional<ApplicationSignalsAccessDeniedException>.Some(value), default, default, default);

    private static ListGroupingAttributeDefinitionsError AsApplicationSignalsThrottlingException(ApplicationSignalsThrottlingException value) =>
        new(default, Optional<ApplicationSignalsThrottlingException>.Some(value), default, default);

    private static ListGroupingAttributeDefinitionsError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static ListGroupingAttributeDefinitionsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetApplicationSignalsAccessDeniedException([NotNullWhen(true)] out ApplicationSignalsAccessDeniedException? value) =>
        _applicationSignalsAccessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetApplicationSignalsThrottlingException([NotNullWhen(true)] out ApplicationSignalsThrottlingException? value) =>
        _applicationSignalsThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ApplicationSignalsAccessDeniedException, TResult> onApplicationSignalsAccessDeniedException,
        Func<ApplicationSignalsThrottlingException, TResult> onApplicationSignalsThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetApplicationSignalsAccessDeniedException(
                out var applicationSignalsAccessDeniedExceptionValue) => onApplicationSignalsAccessDeniedException(
                applicationSignalsAccessDeniedExceptionValue),
            _ when TryGetApplicationSignalsThrottlingException(
                out var applicationSignalsThrottlingExceptionValue) => onApplicationSignalsThrottlingException(
                applicationSignalsThrottlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListGroupingAttributeDefinitionsError)} holds no value.")
        };

    public void Match(Action<ApplicationSignalsAccessDeniedException> onApplicationSignalsAccessDeniedException,
        Action<ApplicationSignalsThrottlingException> onApplicationSignalsThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetApplicationSignalsAccessDeniedException(
            out var applicationSignalsAccessDeniedExceptionValue)) onApplicationSignalsAccessDeniedException(
            applicationSignalsAccessDeniedExceptionValue);
        else if (TryGetApplicationSignalsThrottlingException(
            out var applicationSignalsThrottlingExceptionValue)) onApplicationSignalsThrottlingException(
            applicationSignalsThrottlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListGroupingAttributeDefinitionsError)} holds no value.");
    }

    private static Task<ListGroupingAttributeDefinitionsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<ApplicationSignalsAccessDeniedException>().As(
                AsApplicationSignalsAccessDeniedException),
            429 => response.Json<ApplicationSignalsThrottlingException>().As(AsApplicationSignalsThrottlingException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListGroupingAttributeDefinitionsError> Response { get; } = new(Create);
}
