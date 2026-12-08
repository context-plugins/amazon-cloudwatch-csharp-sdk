using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class CreateMonitorError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<InternetmonitorConflictException> _internetmonitorConflictExceptionValue;

    private readonly Optional<InternetmonitorThrottlingException> _internetmonitorThrottlingExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private CreateMonitorError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<InternetmonitorConflictException> internetmonitorConflictExceptionValue,
        Optional<InternetmonitorThrottlingException> internetmonitorThrottlingExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _internetmonitorConflictExceptionValue = internetmonitorConflictExceptionValue;
        _internetmonitorThrottlingExceptionValue = internetmonitorThrottlingExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static CreateMonitorError AsAccessDeniedException(AccessDeniedException value) =>
        new(Optional<AccessDeniedException>.Some(value), default, default, default, default, default);

    private static CreateMonitorError AsInternalServerException(InternalServerException value) =>
        new(default, Optional<InternalServerException>.Some(value), default, default, default, default);

    private static CreateMonitorError AsInternetmonitorConflictException(InternetmonitorConflictException value) =>
        new(default, default, Optional<InternetmonitorConflictException>.Some(value), default, default, default);

    private static CreateMonitorError AsInternetmonitorThrottlingException(InternetmonitorThrottlingException value) =>
        new(default, default, default, Optional<InternetmonitorThrottlingException>.Some(value), default, default);

    private static CreateMonitorError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static CreateMonitorError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetInternetmonitorConflictException([NotNullWhen(true)] out InternetmonitorConflictException? value) =>
        _internetmonitorConflictExceptionValue.TryGetValue(out value);

    public bool TryGetInternetmonitorThrottlingException([NotNullWhen(true)] out InternetmonitorThrottlingException? value) =>
        _internetmonitorThrottlingExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<InternetmonitorConflictException, TResult> onInternetmonitorConflictException,
        Func<InternetmonitorThrottlingException, TResult> onInternetmonitorThrottlingException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetInternetmonitorConflictException(
                out var internetmonitorConflictExceptionValue) => onInternetmonitorConflictException(
                internetmonitorConflictExceptionValue),
            _ when TryGetInternetmonitorThrottlingException(
                out var internetmonitorThrottlingExceptionValue) => onInternetmonitorThrottlingException(
                internetmonitorThrottlingExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateMonitorError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<InternalServerException> onInternalServerException,
        Action<InternetmonitorConflictException> onInternetmonitorConflictException,
        Action<InternetmonitorThrottlingException> onInternetmonitorThrottlingException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetInternetmonitorConflictException(
            out var internetmonitorConflictExceptionValue)) onInternetmonitorConflictException(
            internetmonitorConflictExceptionValue);
        else if (TryGetInternetmonitorThrottlingException(
            out var internetmonitorThrottlingExceptionValue)) onInternetmonitorThrottlingException(
            internetmonitorThrottlingExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateMonitorError)} holds no value.");
    }

    private static Task<CreateMonitorError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            409 => response.Json<InternetmonitorConflictException>().As(AsInternetmonitorConflictException),
            429 => response.Json<InternetmonitorThrottlingException>().As(AsInternetmonitorThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateMonitorError> Response { get; } = new(Create);
}
