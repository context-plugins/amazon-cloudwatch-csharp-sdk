using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The status of the integration that you just created. After you create an integration, it takes a few minutes to complete. During this time, you'll see the status as PROVISIONING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntegrationStatusPutIntegrationResponse>))]
public sealed class IntegrationStatusPutIntegrationResponse : OpenStringEnum<IntegrationStatusPutIntegrationResponse>
{
    private IntegrationStatusPutIntegrationResponse(string value) : base(value)
    {
    }

    public static readonly IntegrationStatusPutIntegrationResponse Provisioning = new("PROVISIONING");

    public static readonly IntegrationStatusPutIntegrationResponse Active = new("ACTIVE");

    public static readonly IntegrationStatusPutIntegrationResponse Failed = new("FAILED");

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
