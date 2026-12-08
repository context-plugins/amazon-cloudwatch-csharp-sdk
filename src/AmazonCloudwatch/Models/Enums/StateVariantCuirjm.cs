using System;
using System.Text.Json.Serialization;
using AmazonCloudwatch.Core.Enum;

namespace AmazonCloudwatch.Models.Enums;

/// <summary>
/// The current state of the scheduled query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVariantCuirjm>))]
public sealed class StateVariantCuirjm : OpenStringEnum<StateVariantCuirjm>
{
    private StateVariantCuirjm(string value) : base(value)
    {
    }

    public static readonly StateVariantCuirjm Enabled = new("ENABLED");

    public static readonly StateVariantCuirjm Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
