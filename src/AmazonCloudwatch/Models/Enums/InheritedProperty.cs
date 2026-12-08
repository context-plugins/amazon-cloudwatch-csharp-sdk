using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<InheritedProperty>))]
public sealed class InheritedProperty : OpenStringEnum<InheritedProperty>
{
    private InheritedProperty(string value) : base(value)
    {
    }

    public static readonly InheritedProperty AccountDataProtection = new("ACCOUNT_DATA_PROTECTION");

    public TResult Match<TResult>(Func<TResult> onAccountDataProtection, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountDataProtection => onAccountDataProtection(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountDataProtection, Action<string> otherwise)
    {
        if (this == AccountDataProtection) onAccountDataProtection();
        else otherwise(Value);
    }
}
