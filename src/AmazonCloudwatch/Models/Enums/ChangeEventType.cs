using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The type of change event that occurred, such as DEPLOYMENT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChangeEventType>))]
public sealed class ChangeEventType : OpenStringEnum<ChangeEventType>
{
    private ChangeEventType(string value) : base(value)
    {
    }

    public static readonly ChangeEventType Deployment = new("DEPLOYMENT");

    public static readonly ChangeEventType Configuration = new("CONFIGURATION");

    public TResult Match<TResult>(Func<TResult> onDeployment,
        Func<TResult> onConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deployment => onDeployment(),
            _ when this == Configuration => onConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeployment, Action onConfiguration, Action<string> otherwise)
    {
        if (this == Deployment) onDeployment();
        else if (this == Configuration) onConfiguration();
        else otherwise(Value);
    }
}
