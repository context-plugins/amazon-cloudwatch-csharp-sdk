using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current status of this resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonCloudWatchIntegrationApi>))]
public sealed class StatusAmazonCloudWatchIntegrationApi : OpenStringEnum<StatusAmazonCloudWatchIntegrationApi>
{
    private StatusAmazonCloudWatchIntegrationApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonCloudWatchIntegrationApi Active = new("ACTIVE");

    public static readonly StatusAmazonCloudWatchIntegrationApi NotFound = new("NOT_FOUND");

    public static readonly StatusAmazonCloudWatchIntegrationApi Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onNotFound,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == NotFound => onNotFound(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onNotFound, Action onError, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == NotFound) onNotFound();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
