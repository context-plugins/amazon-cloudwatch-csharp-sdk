using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class DeleteSinkError : ApiError
{
    private readonly Optional<OamConflictException> _oamConflictExceptionValue;

    private readonly Optional<OamInternalServiceFault> _oamInternalServiceFaultValue;

    private readonly Optional<OamInvalidParameterException> _oamInvalidParameterExceptionValue;

    private readonly Optional<OamResourceNotFoundException> _oamResourceNotFoundExceptionValue;

    private DeleteSinkError(Optional<OamConflictException> oamConflictExceptionValue,
        Optional<OamInternalServiceFault> oamInternalServiceFaultValue,
        Optional<OamInvalidParameterException> oamInvalidParameterExceptionValue,
        Optional<OamResourceNotFoundException> oamResourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _oamConflictExceptionValue = oamConflictExceptionValue;
        _oamInternalServiceFaultValue = oamInternalServiceFaultValue;
        _oamInvalidParameterExceptionValue = oamInvalidParameterExceptionValue;
        _oamResourceNotFoundExceptionValue = oamResourceNotFoundExceptionValue;
    }

    private static DeleteSinkError AsOamConflictException(OamConflictException value) =>
        new(Optional<OamConflictException>.Some(value), default, default, default, default);

    private static DeleteSinkError AsOamInternalServiceFault(OamInternalServiceFault value) =>
        new(default, Optional<OamInternalServiceFault>.Some(value), default, default, default);

    private static DeleteSinkError AsOamInvalidParameterException(OamInvalidParameterException value) =>
        new(default, default, Optional<OamInvalidParameterException>.Some(value), default, default);

    private static DeleteSinkError AsOamResourceNotFoundException(OamResourceNotFoundException value) =>
        new(default, default, default, Optional<OamResourceNotFoundException>.Some(value), default);

    private static DeleteSinkError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetOamConflictException([NotNullWhen(true)] out OamConflictException? value) =>
        _oamConflictExceptionValue.TryGetValue(out value);

    public bool TryGetOamInternalServiceFault([NotNullWhen(true)] out OamInternalServiceFault? value) =>
        _oamInternalServiceFaultValue.TryGetValue(out value);

    public bool TryGetOamInvalidParameterException([NotNullWhen(true)] out OamInvalidParameterException? value) =>
        _oamInvalidParameterExceptionValue.TryGetValue(out value);

    public bool TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value) =>
        _oamResourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<OamConflictException, TResult> onOamConflictException,
        Func<OamInternalServiceFault, TResult> onOamInternalServiceFault,
        Func<OamInvalidParameterException, TResult> onOamInvalidParameterException,
        Func<OamResourceNotFoundException, TResult> onOamResourceNotFoundException,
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
            _ when TryGetOamResourceNotFoundException(
                out var oamResourceNotFoundExceptionValue) => onOamResourceNotFoundException(
                oamResourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteSinkError)} holds no value.")
        };

    public void Match(Action<OamConflictException> onOamConflictException,
        Action<OamInternalServiceFault> onOamInternalServiceFault,
        Action<OamInvalidParameterException> onOamInvalidParameterException,
        Action<OamResourceNotFoundException> onOamResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetOamConflictException(out var oamConflictExceptionValue)) onOamConflictException(
            oamConflictExceptionValue);
        else if (TryGetOamInternalServiceFault(out var oamInternalServiceFaultValue)) onOamInternalServiceFault(
            oamInternalServiceFaultValue);
        else if (TryGetOamInvalidParameterException(
            out var oamInvalidParameterExceptionValue)) onOamInvalidParameterException(
            oamInvalidParameterExceptionValue);
        else if (TryGetOamResourceNotFoundException(
            out var oamResourceNotFoundExceptionValue)) onOamResourceNotFoundException(
            oamResourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteSinkError)} holds no value.");
    }

    private static Task<DeleteSinkError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<OamInvalidParameterException>().As(AsOamInvalidParameterException),
            404 => response.Json<OamResourceNotFoundException>().As(AsOamResourceNotFoundException),
            409 => response.Json<OamConflictException>().As(AsOamConflictException),
            500 => response.Json<OamInternalServiceFault>().As(AsOamInternalServiceFault),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteSinkError> Response { get; } = new(Create);
}
