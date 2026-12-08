using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies whether to also delete the Lambda functions and layers used by this canary when the canary is deleted. If you omit this parameter, the default of AUTOMATIC is used, which means that the Lambda functions and layers will be deleted when the canary is deleted. If the value of this parameter is OFF, then the value of the DeleteLambda parameter of the DeleteCanary operation determines whether the Lambda functions and layers will be deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProvisionedResourceCleanupCanaryDryRunStartRequest>))]
public sealed class ProvisionedResourceCleanupCanaryDryRunStartRequest : OpenStringEnum<ProvisionedResourceCleanupCanaryDryRunStartRequest>
{
    private ProvisionedResourceCleanupCanaryDryRunStartRequest(string value) : base(value)
    {
    }

    public static readonly ProvisionedResourceCleanupCanaryDryRunStartRequest Automatic = new("AUTOMATIC");

    public static readonly ProvisionedResourceCleanupCanaryDryRunStartRequest Off = new("OFF");

    public TResult Match<TResult>(Func<TResult> onAutomatic, Func<TResult> onOff, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Off => onOff(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic, Action onOff, Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Off) onOff();
        else otherwise(Value);
    }
}
