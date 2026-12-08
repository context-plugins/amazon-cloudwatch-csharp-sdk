using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class CreateSinkError : ApiError
{
    private readonly Optional<OamConflictException> _oamConflictExceptionValue;

    private readonly Optional<OamInternalServiceFault> _oamInternalServiceFaultValue;

    private readonly Optional<OamInvalidParameterException> _oamInvalidParameterExceptionValue;

    private readonly Optional<OamServiceQuotaExceededException> _oamServiceQuotaExceededExceptionValue;

    private CreateSinkError(Optional<OamConflictException> oamConflictExceptionValue,
        Optional<OamInternalServiceFault> oamInternalServiceFaultValue,
        Optional<OamInvalidParameterException> oamInvalidParameterExceptionValue,
        Optional<OamServiceQuotaExceededException> oamServiceQuotaExceededExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _oamConflictExceptionValue = oamConflictExceptionValue;
        _oamInternalServiceFaultValue = oamInternalServiceFaultValue;
        _oamInvalidParameterExceptionValue = oamInvalidParameterExceptionValue;
        _oamServiceQuotaExceededExceptionValue = oamServiceQuotaExceededExceptionValue;
    }

    private static CreateSinkError AsOamConflictException(OamConflictException value) =>
        new(Optional<OamConflictException>.Some(value), default, default, default, default);

    private static CreateSinkError AsOamInternalServiceFault(OamInternalServiceFault value) =>
        new(default, Optional<OamInternalServiceFault>.Some(value), default, default, default);

    private static CreateSinkError AsOamInvalidParameterException(OamInvalidParameterException value) =>
        new(default, default, Optional<OamInvalidParameterException>.Some(value), default, default);

    private static CreateSinkError AsOamServiceQuotaExceededException(OamServiceQuotaExceededException value) =>
        new(default, default, default, Optional<OamServiceQuotaExceededException>.Some(value), default);

    private static CreateSinkError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetOamConflictException([NotNullWhen(true)] out OamConflictException? value) =>
        _oamConflictExceptionValue.TryGetValue(out value);

    public bool TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value) =>
        _oamInternalServiceFaultValue.TryGetValue(out value);

    public bool TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value) =>
        _oamInvalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetOamServiceQuotaExceededException([NotNullWhen(true)] out OamServiceQuotaExceededException? value) =>
        _oamServiceQuotaExceededExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<OamConflictException, TResult> onOamConflictException,
        Func<OamInternalServiceFault, TResult> onOamInternalServiceFault,
        Func<OamInvalidParameterException, TResult> onOamInvalidParameterException,
        Func<OamServiceQuotaExceededException, TResult> onOamServiceQuotaExceededException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetOamConflictException(out var oamConflictExceptionValue) => onOamConflictException(
                oamConflictExceptionValue),
            _ when TryGetOamInternalServiceFault(out var oamInternalServiceFaultValue) => onOamInternalServiceFault(
                oamInternalServiceFaultValue),
            _ when TryGetOamInvalidParameterException(
                out var oamInvalidParameterExceptionValue) => onOamInvalidParameterException(
                oamInvalidParameterExceptionValue),
            _ when TryGetOamServiceQuotaExceededException(
                out var oamServiceQuotaExceededExceptionValue) => onOamServiceQuotaExceededException(
                oamServiceQuotaExceededExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateSinkError)} holds no value.")
        };

    public void Match(Action<OamConflictException> onOamConflictException,
        Action<OamInternalServiceFault> onOamInternalServiceFault,
        Action<OamInvalidParameterException> onOamInvalidParameterException,
        Action<OamServiceQuotaExceededException> onOamServiceQuotaExceededException,
        Action<RawError> otherwise)
    {
        if (TryGetOamConflictException(out var oamConflictExceptionValue)) onOamConflictException(
            oamConflictExceptionValue);
        else if (TryGetOamInternalServiceFault(out var oamInternalServiceFaultValue)) onOamInternalServiceFault(
            oamInternalServiceFaultValue);
        else if (TryGetOamInvalidParameterException(
            out var oamInvalidParameterExceptionValue)) onOamInvalidParameterException(
            oamInvalidParameterExceptionValue);
        else if (TryGetOamServiceQuotaExceededException(
            out var oamServiceQuotaExceededExceptionValue)) onOamServiceQuotaExceededException(
            oamServiceQuotaExceededExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateSinkError)} holds no value.");
    }

    private static Task<CreateSinkError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OamInvalidParameterException>().As(AsOamInvalidParameterException),
            409 => response.Json<OamConflictException>().As(AsOamConflictException),
            429 => response.Json<OamServiceQuotaExceededException>().As(AsOamServiceQuotaExceededException),
            500 => response.Json<OamInternalServiceFault>().As(AsOamInternalServiceFault),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateSinkError> Response { get; } = new(Create);
}
