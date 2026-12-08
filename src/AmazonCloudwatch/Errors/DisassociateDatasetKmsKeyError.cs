using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Errors;

public sealed class DisassociateDatasetKmsKeyError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DisassociateDatasetKmsKeyError(Optional<RawError> noContentValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DisassociateDatasetKmsKeyError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DisassociateDatasetKmsKeyError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DisassociateDatasetKmsKeyError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DisassociateDatasetKmsKeyError)} holds no value.");
    }

    private static Task<DisassociateDatasetKmsKeyError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            404 or 409 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DisassociateDatasetKmsKeyError> Response { get; } = new(Create);
}
