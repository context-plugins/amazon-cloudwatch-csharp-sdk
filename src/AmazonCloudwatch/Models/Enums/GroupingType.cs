using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// Application Insights can create applications based on a resource group or on an account. To create an account-based application using all of the resources in the account, set this parameter to ACCOUNT_BASED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GroupingType>))]
public sealed class GroupingType : OpenStringEnum<GroupingType>
{
    private GroupingType(string value) : base(value)
    {
    }

    public static readonly GroupingType AccountBased = new("ACCOUNT_BASED");

    public TResult Match<TResult>(Func<TResult> onAccountBased, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountBased => onAccountBased(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountBased, Action<string> otherwise)
    {
        if (this == AccountBased) onAccountBased();
        else otherwise(Value);
    }
}
