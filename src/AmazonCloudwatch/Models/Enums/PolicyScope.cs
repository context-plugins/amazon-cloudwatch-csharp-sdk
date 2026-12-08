using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies the scope of the resource policy. Valid values are ACCOUNT or RESOURCE. When not specified, defaults to ACCOUNT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyScope>))]
public sealed class PolicyScope : OpenStringEnum<PolicyScope>
{
    private PolicyScope(string value) : base(value)
    {
    }

    public static readonly PolicyScope Account = new("ACCOUNT");

    public static readonly PolicyScope Resource = new("RESOURCE");

    public TResult Match<TResult>(Func<TResult> onAccount, Func<TResult> onResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Account => onAccount(),
            _ when this == Resource => onResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccount, Action onResource, Action<string> otherwise)
    {
        if (this == Account) onAccount();
        else if (this == Resource) onResource();
        else otherwise(Value);
    }
}
