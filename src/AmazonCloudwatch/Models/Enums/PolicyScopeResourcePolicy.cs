using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Specifies scope of the resource policy. Valid values are ACCOUNT or RESOURCE.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PolicyScopeResourcePolicy>))]
public sealed class PolicyScopeResourcePolicy : OpenStringEnum<PolicyScopeResourcePolicy>
{
    private PolicyScopeResourcePolicy(string value) : base(value)
    {
    }

    public static readonly PolicyScopeResourcePolicy Account = new("ACCOUNT");

    public static readonly PolicyScopeResourcePolicy Resource = new("RESOURCE");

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
