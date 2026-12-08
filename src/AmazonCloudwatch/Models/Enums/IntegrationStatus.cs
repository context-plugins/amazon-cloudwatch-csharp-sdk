using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current status of this integration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntegrationStatus>))]
public sealed class IntegrationStatus : OpenStringEnum<IntegrationStatus>
{
    private IntegrationStatus(string value) : base(value)
    {
    }

    public static readonly IntegrationStatus Provisioning = new("PROVISIONING");

    public static readonly IntegrationStatus Active = new("ACTIVE");

    public static readonly IntegrationStatus Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onProvisioning,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Provisioning => onProvisioning(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onProvisioning, Action onActive, Action onFailed, Action<string> otherwise)
    {
        if (this == Provisioning) onProvisioning();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
