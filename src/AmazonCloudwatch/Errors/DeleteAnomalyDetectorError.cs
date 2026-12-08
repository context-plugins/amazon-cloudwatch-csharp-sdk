using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudwatch.Core.ErrorResponse;
using AmazonCloudwatch.Core.Models;

namespace AmazonCloudwatch.Errors;

public sealed class DeleteAnomalyDetectorError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private DeleteAnomalyDetectorError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static DeleteAnomalyDetectorError AsNoContent(RawError value) =>
        new(Optional<RawError>.Some(value), default);

    private static DeleteAnomalyDetectorError AsFallback(RawError value) =>
        new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(DeleteAnomalyDetectorError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(DeleteAnomalyDetectorError)} holds no value.");
    }

    private static Task<DeleteAnomalyDetectorError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 404 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<DeleteAnomalyDetectorError> Response { get; } = new(Create);
}
