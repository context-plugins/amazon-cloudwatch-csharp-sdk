using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class TagResource1Error : ApiError
{
    private readonly Optional<OamResourceNotFoundException> _oamResourceNotFoundExceptionValue;

    private readonly Optional<TooManyTagsException> _tooManyTagsExceptionValue;

    private TagResource1Error(Optional<OamResourceNotFoundException> oamResourceNotFoundExceptionValue,
        Optional<TooManyTagsException> tooManyTagsExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _oamResourceNotFoundExceptionValue = oamResourceNotFoundExceptionValue;
        _tooManyTagsExceptionValue = tooManyTagsExceptionValue;
    }

    private static TagResource1Error AsOamResourceNotFoundException(OamResourceNotFoundException value) =>
        new(Optional<OamResourceNotFoundException>.Some(value), default, default);

    private static TagResource1Error AsTooManyTagsException(TooManyTagsException value) =>
        new(default, Optional<TooManyTagsException>.Some(value), default);

    private static TagResource1Error AsFallback(RawError value) =>
        new(default, default, Optional<RawError>.Some(value));

    public bool TryGetOamResourceNotFoundException([NotNullWhen(true)] out OamResourceNotFoundException? value) =>
        _oamResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetTooManyTagsException([NotNullWhen(true)] out TooManyTagsException? value) =>
        _tooManyTagsExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<OamResourceNotFoundException, TResult> onOamResourceNotFoundException,
        Func<TooManyTagsException, TResult> onTooManyTagsException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetOamResourceNotFoundException(
                out var oamResourceNotFoundExceptionValue) => onOamResourceNotFoundException(
                oamResourceNotFoundExceptionValue),
            _ when TryGetTooManyTagsException(out var tooManyTagsExceptionValue) => onTooManyTagsException(
                tooManyTagsExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(TagResource1Error)} holds no value.")
        };

    public void Match(Action<OamResourceNotFoundException> onOamResourceNotFoundException,
        Action<TooManyTagsException> onTooManyTagsException,
        Action<RawError> otherwise)
    {
        if (TryGetOamResourceNotFoundException(
            out var oamResourceNotFoundExceptionValue)) onOamResourceNotFoundException(
            oamResourceNotFoundExceptionValue);
        else if (TryGetTooManyTagsException(out var tooManyTagsExceptionValue)) onTooManyTagsException(
            tooManyTagsExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(TagResource1Error)} holds no value.");
    }

    private static Task<TagResource1Error> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<TooManyTagsException>().As(AsTooManyTagsException),
            404 => response.Json<OamResourceNotFoundException>().As(AsOamResourceNotFoundException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<TagResource1Error> Response { get; } = new(Create);
}
