using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Error code indicating the type of failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonCloudWatchOperationsApi>))]
public sealed class CodeAmazonCloudWatchOperationsApi : OpenStringEnum<CodeAmazonCloudWatchOperationsApi>
{
    private CodeAmazonCloudWatchOperationsApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonCloudWatchOperationsApi ResourceNotFoundException = new(
        "ResourceNotFoundException");

    public static readonly CodeAmazonCloudWatchOperationsApi AccessDeniedException = new("AccessDeniedException");

    public static readonly CodeAmazonCloudWatchOperationsApi InternalServiceException = new("InternalServiceException");

    public TResult Match<TResult>(Func<TResult> onResourceNotFoundException,
        Func<TResult> onAccessDeniedException,
        Func<TResult> onInternalServiceException,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceNotFoundException => onResourceNotFoundException(),
            _ when this == AccessDeniedException => onAccessDeniedException(),
            _ when this == InternalServiceException => onInternalServiceException(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceNotFoundException,
        Action onAccessDeniedException,
        Action onInternalServiceException,
        Action<string> otherwise)
    {
        if (this == ResourceNotFoundException) onResourceNotFoundException();
        else if (this == AccessDeniedException) onAccessDeniedException();
        else if (this == InternalServiceException) onInternalServiceException();
        else otherwise(Value);
    }
}
