using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The method used by Application Insights to onboard your resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DiscoveryType>))]
public sealed class DiscoveryType : OpenStringEnum<DiscoveryType>
{
    private DiscoveryType(string value) : base(value)
    {
    }

    public static readonly DiscoveryType ResourceGroupBased = new("RESOURCE_GROUP_BASED");

    public static readonly DiscoveryType AccountBased = new("ACCOUNT_BASED");

    public TResult Match<TResult>(Func<TResult> onResourceGroupBased,
        Func<TResult> onAccountBased,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceGroupBased => onResourceGroupBased(),
            _ when this == AccountBased => onAccountBased(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceGroupBased, Action onAccountBased, Action<string> otherwise)
    {
        if (this == ResourceGroupBased) onResourceGroupBased();
        else if (this == AccountBased) onAccountBased();
        else otherwise(Value);
    }
}
