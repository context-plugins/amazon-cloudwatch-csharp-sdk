using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;
using AmazonCloudwatch.Models;

namespace AmazonCloudwatch.Errors;

public sealed class ListAssociatedGroupsError : ApiError
{
    private readonly Optional<SyntheticsInternalServerException> _syntheticsInternalServerExceptionValue;

    private readonly Optional<SyntheticsResourceNotFoundException> _syntheticsResourceNotFoundExceptionValue;

    private readonly Optional<SyntheticsValidationException> _syntheticsValidationExceptionValue;

    private ListAssociatedGroupsError(Optional<SyntheticsInternalServerException> syntheticsInternalServerExceptionValue,
        Optional<SyntheticsResourceNotFoundException> syntheticsResourceNotFoundExceptionValue,
        Optional<SyntheticsValidationException> syntheticsValidationExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _syntheticsInternalServerExceptionValue = syntheticsInternalServerExceptionValue;
        _syntheticsResourceNotFoundExceptionValue = syntheticsResourceNotFoundExceptionValue;
        _syntheticsValidationExceptionValue = syntheticsValidationExceptionValue;
    }

    private static ListAssociatedGroupsError AsSyntheticsInternalServerException(SyntheticsInternalServerException value) =>
        new(Optional<SyntheticsInternalServerException>.Some(value), default, default, default);

    private static ListAssociatedGroupsError AsSyntheticsResourceNotFoundException(SyntheticsResourceNotFoundException value) =>
        new(default, Optional<SyntheticsResourceNotFoundException>.Some(value), default, default);

    private static ListAssociatedGroupsError AsSyntheticsValidationException(SyntheticsValidationException value) =>
        new(default, default, Optional<SyntheticsValidationException>.Some(value), default);

    private static ListAssociatedGroupsError AsFallback(RawError value) =>
        new(default, default, default, Optional<RawError>.Some(value));

    public bool TryGetSyntheticsInternalServerException([NotNullWhen(true)] out SyntheticsInternalServerException? value) =>
        _syntheticsInternalServerExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsResourceNotFoundException([NotNullWhen(true)] out SyntheticsResourceNotFoundException? value) =>
        _syntheticsResourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetSyntheticsValidationException([NotNullWhen(true)] out SyntheticsValidationException? value) =>
        _syntheticsValidationExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<SyntheticsInternalServerException, TResult> onSyntheticsInternalServerException,
        Func<SyntheticsResourceNotFoundException, TResult> onSyntheticsResourceNotFoundException,
        Func<SyntheticsValidationException, TResult> onSyntheticsValidationException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSyntheticsInternalServerException(
                out var syntheticsInternalServerExceptionValue) => onSyntheticsInternalServerException(
                syntheticsInternalServerExceptionValue),
            _ when TryGetSyntheticsResourceNotFoundException(
                out var syntheticsResourceNotFoundExceptionValue) => onSyntheticsResourceNotFoundException(
                syntheticsResourceNotFoundExceptionValue),
            _ when TryGetSyntheticsValidationException(
                out var syntheticsValidationExceptionValue) => onSyntheticsValidationException(
                syntheticsValidationExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListAssociatedGroupsError)} holds no value.")
        };

    public void Match(Action<SyntheticsInternalServerException> onSyntheticsInternalServerException,
        Action<SyntheticsResourceNotFoundException> onSyntheticsResourceNotFoundException,
        Action<SyntheticsValidationException> onSyntheticsValidationException,
        Action<RawError> otherwise)
    {
        if (TryGetSyntheticsInternalServerException(
            out var syntheticsInternalServerExceptionValue)) onSyntheticsInternalServerException(
            syntheticsInternalServerExceptionValue);
        else if (TryGetSyntheticsResourceNotFoundException(
            out var syntheticsResourceNotFoundExceptionValue)) onSyntheticsResourceNotFoundException(
            syntheticsResourceNotFoundExceptionValue);
        else if (TryGetSyntheticsValidationException(
            out var syntheticsValidationExceptionValue)) onSyntheticsValidationException(
            syntheticsValidationExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListAssociatedGroupsError)} holds no value.");
    }

    private static Task<ListAssociatedGroupsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SyntheticsValidationException>().As(AsSyntheticsValidationException),
            404 => response.Json<SyntheticsResourceNotFoundException>().As(AsSyntheticsResourceNotFoundException),
            500 => response.Json<SyntheticsInternalServerException>().As(AsSyntheticsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListAssociatedGroupsError> Response { get; } = new(Create);
}
