using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The processing status of the destination delivery.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusScheduledQueryDestination>))]
public sealed class StatusScheduledQueryDestination : OpenStringEnum<StatusScheduledQueryDestination>
{
    private StatusScheduledQueryDestination(string value) : base(value)
    {
    }

    public static readonly StatusScheduledQueryDestination InProgress = new("IN_PROGRESS");

    public static readonly StatusScheduledQueryDestination ClientError = new("CLIENT_ERROR");

    public static readonly StatusScheduledQueryDestination Failed = new("FAILED");

    public static readonly StatusScheduledQueryDestination Complete = new("COMPLETE");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onClientError,
        Func<TResult> onFailed,
        Func<TResult> onComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == ClientError => onClientError(),
            _ when this == Failed => onFailed(),
            _ when this == Complete => onComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onClientError,
        Action onFailed,
        Action onComplete,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == ClientError) onClientError();
        else if (this == Failed) onFailed();
        else if (this == Complete) onComplete();
        else otherwise(Value);
    }
}
