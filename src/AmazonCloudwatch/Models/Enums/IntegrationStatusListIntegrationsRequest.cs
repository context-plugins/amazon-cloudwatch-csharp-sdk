using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// To limit the results to integrations with a certain status, specify that status here.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IntegrationStatusListIntegrationsRequest>))]
public sealed class IntegrationStatusListIntegrationsRequest : OpenStringEnum<IntegrationStatusListIntegrationsRequest>
{
    private IntegrationStatusListIntegrationsRequest(string value) : base(value)
    {
    }

    public static readonly IntegrationStatusListIntegrationsRequest Provisioning = new("PROVISIONING");

    public static readonly IntegrationStatusListIntegrationsRequest Active = new("ACTIVE");

    public static readonly IntegrationStatusListIntegrationsRequest Failed = new("FAILED");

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
